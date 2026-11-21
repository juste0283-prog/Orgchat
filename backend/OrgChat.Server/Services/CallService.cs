using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using OrgChat.Core.Constants;
using OrgChat.Core.Contracts.Calls;
using OrgChat.Core.Contracts.Services;
using OrgChat.Core.Entities;
using OrgChat.Core.Enums;
using OrgChat.Infrastructure.Data;

namespace OrgChat.Server.Services;

/// <summary>
/// Gestion des appels audio 1:1 : création, acceptation, refus, fin et
/// résolution du pair. Le média ne transite pas par le serveur (WebRTC pair à
/// pair) ; seules les métadonnées de l'appel sont persistées (aucun contenu).
/// </summary>
public sealed class CallService
{
    private static readonly CallStatus[] ActiveStatuses =
        { CallStatus.Ringing, CallStatus.Accepted };

    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public CallService(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<CallDto> StartAsync(
        int conversationId,
        int userId,
        Func<int, bool>? isPeerOnline = null)
    {
        var conversation = await _db.Conversations
            .Include(c => c.Participants)
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(c => c.Id == conversationId)
            ?? throw new HubException("Conversation introuvable.");

        var me = conversation.Participants.FirstOrDefault(p => p.UserId == userId)
            ?? throw new HubException("Accès refusé à cette conversation.");

        if (conversation.Type != ConversationType.Private || conversation.Participants.Count != 2)
            throw new HubException("Les appels audio sont réservés aux conversations à deux participants.");

        var peer = conversation.Participants.First(p => p.UserId != userId);

        if (isPeerOnline is not null && !isPeerOnline(peer.UserId))
            throw new HubException("Ce contact n'est pas en ligne : impossible de lancer l'appel.");

        var alreadyActive = await _db.Calls.AnyAsync(c =>
            c.ConversationId == conversationId && ActiveStatuses.Contains(c.Status));
        if (alreadyActive)
            throw new HubException("Un appel est déjà en cours sur cette conversation.");

        var call = new Call
        {
            ConversationId = conversationId,
            InitiatorId = userId,
            StartedAt = DateTime.UtcNow,
            Status = CallStatus.Ringing
        };

        _db.Calls.Add(call);
        await _db.SaveChangesAsync();

        // Audit : métadonnées seulement (participants et identifiant d'appel).
        await _audit.LogAsync(
            userId,
            AuditActions.CallStarted,
            "Call",
            call.Id.ToString(),
            $"conversation={conversationId};peer={peer.UserId}");

        return Map(call, me.User, peer.User);
    }

    public async Task<CallDto> AcceptAsync(int callId, int userId)
    {
        var call = await LoadAsync(callId);
        EnsureParticipant(call, userId);

        if (call.InitiatorId == userId)
            throw new HubException("Seul le destinataire peut accepter l'appel.");

        if (call.Status != CallStatus.Ringing)
            throw new HubException("Cet appel n'est plus en attente.");

        call.Status = CallStatus.Accepted;
        await _db.SaveChangesAsync();

        await _audit.LogAsync(userId, AuditActions.CallAnswered, "Call", call.Id.ToString());

        return Map(call);
    }

    public async Task<CallDto> RejectAsync(int callId, int userId)
    {
        var call = await LoadAsync(callId);
        EnsureParticipant(call, userId);

        if (call.InitiatorId == userId)
            throw new HubException("Seul le destinataire peut refuser l'appel.");

        if (call.Status != CallStatus.Ringing)
            throw new HubException("Cet appel n'est plus en attente.");

        call.Status = CallStatus.Rejected;
        call.EndedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _audit.LogAsync(userId, AuditActions.CallRejected, "Call", call.Id.ToString());

        return Map(call);
    }

    public async Task<CallDto> EndAsync(int callId, int userId)
    {
        var call = await LoadAsync(callId);
        EnsureParticipant(call, userId);

        if (call.Status is CallStatus.Ended or CallStatus.Rejected or CallStatus.Failed)
            return Map(call);

        var wasAnswered = call.Status == CallStatus.Accepted;
        call.Status = CallStatus.Ended;
        call.EndedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            userId,
            AuditActions.CallEnded,
            "Call",
            call.Id.ToString(),
            $"answered={wasAnswered};duration={(int)Math.Max(0, (call.EndedAt.Value - call.StartedAt).TotalSeconds)}s");

        return Map(call);
    }

    /// <summary>
    /// Termine les appels en cours d'un utilisateur (déconnexion, fermeture du
    /// client). Retourne les appels clos afin de prévenir les pairs.
    /// </summary>
    public async Task<IReadOnlyList<CallDto>> EndActiveCallsForUserAsync(int userId)
    {
        var calls = await _db.Calls
            .Include(c => c.Conversation)
                .ThenInclude(c => c.Participants)
                    .ThenInclude(p => p.User)
            .Where(c => ActiveStatuses.Contains(c.Status) &&
                        c.Conversation.Participants.Any(p => p.UserId == userId))
            .ToListAsync();

        if (calls.Count == 0)
            return Array.Empty<CallDto>();

        var ended = new List<CallDto>(calls.Count);
        foreach (var call in calls)
        {
            call.Status = CallStatus.Ended;
            call.EndedAt = DateTime.UtcNow;
            ended.Add(Map(call));
        }

        await _db.SaveChangesAsync();
        return ended;
    }

    /// <summary>Identifiant du pair (l'autre participant) d'un appel.</summary>
    public async Task<int> GetPeerUserIdAsync(int callId, int userId)
    {
        var call = await LoadAsync(callId);
        EnsureParticipant(call, userId);

        if (call.Status is CallStatus.Ended or CallStatus.Rejected or CallStatus.Failed)
            throw new HubException("Cet appel est terminé.");

        return call.Conversation.Participants
            .First(p => p.UserId != userId)
            .UserId;
    }

    public async Task<CallDto?> GetAsync(int callId, int userId)
    {
        var call = await LoadAsync(callId);
        EnsureParticipant(call, userId);
        return Map(call);
    }

    private async Task<Call> LoadAsync(int callId) =>
        await _db.Calls
            .Include(c => c.Conversation)
                .ThenInclude(c => c.Participants)
                    .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(c => c.Id == callId)
        ?? throw new HubException("Appel introuvable.");

    private static void EnsureParticipant(Call call, int userId)
    {
        if (call.Conversation.Participants.All(p => p.UserId != userId))
            throw new HubException("Accès refusé à cet appel.");
    }

    private static CallDto Map(Call call) =>
        Map(call,
            call.Conversation.Participants.First(p => p.UserId == call.InitiatorId).User,
            call.Conversation.Participants.First(p => p.UserId != call.InitiatorId).User);

    private static CallDto Map(Call call, User initiator, User callee) => new()
    {
        Id = call.Id,
        ConversationId = call.ConversationId,
        InitiatorId = call.InitiatorId,
        InitiatorName = DisplayName(initiator),
        CalleeId = callee.Id,
        CalleeName = DisplayName(callee),
        Status = call.Status.ToString(),
        StartedAt = call.StartedAt,
        EndedAt = call.EndedAt
    };

    private static string DisplayName(User user) =>
        string.IsNullOrWhiteSpace(user.DisplayName) ? user.Username : user.DisplayName;
}
