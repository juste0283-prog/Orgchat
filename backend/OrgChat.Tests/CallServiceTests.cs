using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using OrgChat.Core.Constants;
using OrgChat.Core.Contracts.Services;
using OrgChat.Core.Entities;
using OrgChat.Core.Enums;
using OrgChat.Infrastructure.Data;
using OrgChat.Server.Services;
using Xunit;

namespace OrgChat.Tests;

/// <summary>
/// Cycle de vie des appels audio 1:1 : création, acceptation, refus, fin,
/// résolution du pair, contrôles d'accès et nettoyage à la déconnexion.
/// Aucun média n'est manipulé : seules les métadonnées sont vérifiées.
/// </summary>
public class CallServiceTests
{
    private static AppDbContext NewContext(string name) =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name)
            .Options);

    private static User NewUser(string username, int organizationId = 1) => new()
    {
        Username = username,
        Email = $"{username}@example.org",
        DisplayName = username,
        PasswordHash = "PBKDF2-hash",
        IsActive = true,
        OrganizationId = organizationId,
        CreatedAt = DateTime.UtcNow
    };

    private static async Task<(AppDbContext Db, CallService Service, FakeAudit Audit, int AliceId, int BobId, int ConversationId)>
        SeedAsync()
    {
        var db = NewContext(Guid.NewGuid().ToString());
        var alice = NewUser("alice");
        var bob = NewUser("bob");
        db.Users.AddRange(alice, bob);
        await db.SaveChangesAsync();

        var conversation = new Conversation
        {
            Type = ConversationType.Private,
            CreatedById = alice.Id,
            CreatedAt = DateTime.UtcNow
        };
        db.Conversations.Add(conversation);
        await db.SaveChangesAsync();

        db.ConversationParticipants.AddRange(
            new ConversationParticipant { ConversationId = conversation.Id, UserId = alice.Id, JoinedAt = DateTime.UtcNow },
            new ConversationParticipant { ConversationId = conversation.Id, UserId = bob.Id, JoinedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var audit = new FakeAudit();
        return (db, new CallService(db, audit), audit, alice.Id, bob.Id, conversation.Id);
    }

    [Fact]
    public async Task Start_then_accept_then_end_moves_through_states_and_audits()
    {
        var (db, service, audit, aliceId, bobId, conversationId) = await SeedAsync();
        await using var _ = db;

        var call = await service.StartAsync(conversationId, aliceId, _ => true);

        Assert.Equal(aliceId, call.InitiatorId);
        Assert.Equal(bobId, call.CalleeId);
        Assert.Equal("Ringing", call.Status);
        Assert.Contains(audit.Actions, a => a == AuditActions.CallStarted);

        var accepted = await service.AcceptAsync(call.Id, bobId);
        Assert.Equal("Accepted", accepted.Status);
        Assert.Contains(audit.Actions, a => a == AuditActions.CallAnswered);

        var peer = await service.GetPeerUserIdAsync(call.Id, bobId);
        Assert.Equal(aliceId, peer);

        var ended = await service.EndAsync(call.Id, aliceId);
        Assert.Equal("Ended", ended.Status);
        Assert.NotNull(ended.EndedAt);
        Assert.Contains(audit.Actions, a => a == AuditActions.CallEnded);
    }

    [Fact]
    public async Task Start_rejects_offline_peer()
    {
        var (db, service, _, aliceId, _, conversationId) = await SeedAsync();
        await using var _ = db;

        var ex = await Assert.ThrowsAsync<HubException>(
            () => service.StartAsync(conversationId, aliceId, _ => false));

        Assert.Contains("pas en ligne", ex.Message);
    }

    [Fact]
    public async Task Start_rejects_group_conversation()
    {
        var (db, service, _, aliceId, _, _) = await SeedAsync();
        await using var _ = db;

        var group = new Conversation
        {
            Type = ConversationType.Group,
            Title = "Equipe",
            CreatedById = aliceId,
            CreatedAt = DateTime.UtcNow
        };
        db.Conversations.Add(group);
        await db.SaveChangesAsync();
        db.ConversationParticipants.AddRange(
            new ConversationParticipant { ConversationId = group.Id, UserId = aliceId, JoinedAt = DateTime.UtcNow },
            new ConversationParticipant { ConversationId = group.Id, UserId = 999, JoinedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        await Assert.ThrowsAsync<HubException>(() => service.StartAsync(group.Id, aliceId));
    }

    [Fact]
    public async Task Start_rejects_non_participant()
    {
        var (db, service, _, _, _, conversationId) = await SeedAsync();
        await using var _ = db;

        await Assert.ThrowsAsync<HubException>(() => service.StartAsync(conversationId, 4242));
    }

    [Fact]
    public async Task Cannot_start_two_active_calls_on_same_conversation()
    {
        var (db, service, _, aliceId, _, conversationId) = await SeedAsync();
        await using var _ = db;

        await service.StartAsync(conversationId, aliceId, _ => true);

        await Assert.ThrowsAsync<HubException>(() => service.StartAsync(conversationId, aliceId, _ => true));
    }

    [Fact]
    public async Task Only_callee_can_accept_or_reject()
    {
        var (db, service, _, aliceId, bobId, conversationId) = await SeedAsync();
        await using var _ = db;

        var call = await service.StartAsync(conversationId, aliceId, _ => true);

        await Assert.ThrowsAsync<HubException>(() => service.AcceptAsync(call.Id, aliceId));
        await Assert.ThrowsAsync<HubException>(() => service.RejectAsync(call.Id, aliceId));

        var rejected = await service.RejectAsync(call.Id, bobId);
        Assert.Equal("Rejected", rejected.Status);
        Assert.NotNull(rejected.EndedAt);
    }

    [Fact]
    public async Task EndActiveCallsForUser_closes_ringing_and_accepted_calls()
    {
        var (db, service, _, aliceId, bobId, conversationId) = await SeedAsync();
        await using var _ = db;

        var ringing = await service.StartAsync(conversationId, aliceId, _ => true);

        var closed = await service.EndActiveCallsForUserAsync(bobId);

        Assert.Single(closed);
        Assert.Equal(ringing.Id, closed[0].Id);
        Assert.Equal("Ended", closed[0].Status);

        var persisted = await db.Calls.AsNoTracking().FirstAsync(c => c.Id == ringing.Id);
        Assert.Equal(CallStatus.Ended, persisted.Status);
        Assert.NotNull(persisted.EndedAt);
    }

    private sealed class FakeAudit : IAuditService
    {
        public List<string> Actions { get; } = new();

        public Task LogAsync(
            int? actorUserId,
            string action,
            string entityType = "",
            string? entityId = null,
            string? details = null,
            string result = "Success",
            string? ipAddress = null,
            string? userAgent = null)
        {
            Actions.Add(action);
            return Task.CompletedTask;
        }

        public Task LogUserActivityAsync(
            int userId,
            string type,
            string? details = null,
            string? ipAddress = null,
            string? userAgent = null) => Task.CompletedTask;
    }
}
