using Microsoft.AspNetCore.SignalR.Client;
using OrgChat.Client.Models;

namespace OrgChat.Client.Services;

public enum RealtimeState
{
    Disconnected,
    Connecting,
    Connected,
    Reconnecting
}

/// <summary>
/// Encapsule la connexion SignalR au hub /hubs/chat.
/// Le jeton JWT est fourni au hub via AccessTokenProvider.
/// </summary>
public sealed class RealtimeChatService : IAsyncDisposable
{
    private readonly ApiClient _api;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private HubConnection? _connection;
    private bool _disposed;

    public RealtimeChatService(ApiClient api)
    {
        _api = api;
    }

    public RealtimeState State { get; private set; } = RealtimeState.Disconnected;

    public bool IsConnected => _connection?.State == HubConnectionState.Connected;

    public event Action<MessageDto>? MessageReceived;

    public event Action<MessageDto>? MessageUpdated;

    public event Action<MessageDeletedDto>? MessageDeleted;

    public event Action<ConversationDeletedDto>? ConversationDeleted;

    public event Action<ConversationDto>? ConversationUpdated;

    public event Action<ReadReceiptDto>? ConversationRead;

    public event Action<PresenceChangedDto>? PresenceChanged;

    public event Action<UserTypingDto>? UserTyping;

    public event Action<NotificationDto>? NotificationReceived;

    public event Action<CallDto>? IncomingCall;

    public event Action<CallDto>? CallAccepted;

    public event Action<CallDto>? CallRejected;

    public event Action<CallDto>? CallEnded;

    public event Action<CallSignalDto>? CallSignalReceived;

    public event Action<RealtimeState, string?>? StateChanged;

    public event Func<Task>? Reconnected;

    public async Task ConnectAsync(CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _gate.WaitAsync(ct);
        try
        {
            if (_connection is { State: HubConnectionState.Connected })
                return;

            if (_connection is null)
                BuildConnection();

            SetState(RealtimeState.Connecting, null);

            try
            {
                await _connection!.StartAsync(ct);
                SetState(RealtimeState.Connected, null);
            }
            catch (Exception ex)
            {
                SetState(RealtimeState.Disconnected, ex.Message);
                throw;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task DisconnectAsync()
    {
        if (_connection is null)
            return;

        try
        {
            await _connection.StopAsync();
        }
        catch
        {
            // Déconnexion best-effort.
        }
        finally
        {
            SetState(RealtimeState.Disconnected, null);
        }
    }

    public async Task<bool> JoinConversationAsync(int conversationId, CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            return false;

        try
        {
            await _connection.InvokeAsync("JoinConversation", conversationId, ct);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task LeaveConversationAsync(int conversationId, CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            return;

        try
        {
            await _connection.InvokeAsync("LeaveConversation", conversationId, ct);
        }
        catch
        {
            // Sans effet si le groupe a déjà été quitté.
        }
    }

    public async Task SendMessageAsync(int conversationId, string content, CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            throw new InvalidOperationException("La connexion temps réel n'est pas active.");

        await _connection.InvokeAsync("SendMessage", conversationId, content, ct);
    }

    public async Task<ReadReceiptDto?> MarkAsReadAsync(int conversationId, CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            return null;

        try
        {
            return await _connection.InvokeAsync<ReadReceiptDto?>(
                "MarkAsRead", conversationId, ct);
        }
        catch
        {
            return null;
        }
    }

    public async Task<PagedMessageResponse?> GetHistoryAsync(int conversationId, int page, int pageSize, CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            return null;

        return await _connection.InvokeAsync<PagedMessageResponse>(
            "GetHistory", conversationId, page, pageSize, ct);
    }

    public async Task<IReadOnlyCollection<int>> GetOnlineUsersAsync(CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            return Array.Empty<int>();

        try
        {
            return await _connection.InvokeAsync<int[]>("GetOnlineUsers", ct);
        }
        catch
        {
            return Array.Empty<int>();
        }
    }

    public async Task SetTypingAsync(int conversationId, bool isTyping, CancellationToken ct = default)    {
        if (_connection is not { State: HubConnectionState.Connected })
            return;

        try
        {
            await _connection.InvokeAsync(
                isTyping ? "StartTyping" : "StopTyping", conversationId, ct);
        }
        catch
        {
            // L'indicateur de saisie est best-effort.
        }
    }

    // -----------------------------------------------------------------
    // Appels audio (signalisation relayée par le hub)
    // -----------------------------------------------------------------

    public async Task<CallDto> StartCallAsync(int conversationId, CancellationToken ct = default)
    {
        EnsureConnected();
        return await _connection!.InvokeAsync<CallDto>("StartCall", conversationId, ct);
    }

    public async Task AcceptCallAsync(int callId, CancellationToken ct = default)
    {
        EnsureConnected();
        await _connection!.InvokeAsync("AcceptCall", callId, ct);
    }

    public async Task RejectCallAsync(int callId, CancellationToken ct = default)
    {
        EnsureConnected();
        await _connection!.InvokeAsync("RejectCall", callId, ct);
    }

    public async Task EndCallAsync(int callId, CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            return;

        try
        {
            await _connection.InvokeAsync("EndCall", callId, ct);
        }
        catch
        {
            // La fin d'appel est best-effort : la déconnexion clôt aussi l'appel.
        }
    }

    public async Task SendCallSignalAsync(int callId, string type, string payload, CancellationToken ct = default)
    {
        if (_connection is not { State: HubConnectionState.Connected })
            return;

        await _connection.InvokeAsync("SendCallSignal", callId, type, payload, ct);
    }

    private void EnsureConnected()
    {
        if (_connection is not { State: HubConnectionState.Connected })
            throw new InvalidOperationException("La connexion temps réel n'est pas active.");
    }

    private void BuildConnection()
    {
        _connection = new HubConnectionBuilder()
            .WithUrl($"{_api.BaseUrl}/hubs/chat", options =>
            {
                options.AccessTokenProvider = () => Task.FromResult(_api.Token);
            })
            .WithAutomaticReconnect(new[]
            {
                TimeSpan.Zero,
                TimeSpan.FromSeconds(2),
                TimeSpan.FromSeconds(5),
                TimeSpan.FromSeconds(10),
                TimeSpan.FromSeconds(20)
            })
            .Build();

        _connection.On<MessageDto>("ReceiveMessage", message => MessageReceived?.Invoke(message));
        _connection.On<MessageDto>("MessageUpdated", message => MessageUpdated?.Invoke(message));
        _connection.On<MessageDeletedDto>("MessageDeleted", deleted => MessageDeleted?.Invoke(deleted));
        _connection.On<ConversationDeletedDto>("ConversationDeleted", deleted => ConversationDeleted?.Invoke(deleted));
        _connection.On<ConversationDto>("ConversationUpdated", conversation => ConversationUpdated?.Invoke(conversation));
        _connection.On<ReadReceiptDto>("ConversationRead", receipt => ConversationRead?.Invoke(receipt));
        _connection.On<PresenceChangedDto>("PresenceChanged", presence => PresenceChanged?.Invoke(presence));
        _connection.On<UserTypingDto>("UserTyping", typing => UserTyping?.Invoke(typing));
        _connection.On<NotificationDto>("NotificationReceived", notification => NotificationReceived?.Invoke(notification));

        _connection.On<CallDto>("IncomingCall", call => IncomingCall?.Invoke(call));
        _connection.On<CallDto>("CallAccepted", call => CallAccepted?.Invoke(call));
        _connection.On<CallDto>("CallRejected", call => CallRejected?.Invoke(call));
        _connection.On<CallDto>("CallEnded", call => CallEnded?.Invoke(call));
        _connection.On<CallSignalDto>("CallSignal", signal => CallSignalReceived?.Invoke(signal));

        _connection.Reconnecting += error =>
        {
            SetState(RealtimeState.Reconnecting, error?.Message);
            return Task.CompletedTask;
        };

        _connection.Reconnected += _ =>
        {
            SetState(RealtimeState.Connected, null);
            Reconnected?.Invoke();
            return Task.CompletedTask;
        };

        _connection.Closed += error =>
        {
            SetState(RealtimeState.Disconnected, error?.Message);
            return Task.CompletedTask;
        };
    }

    private void SetState(RealtimeState state, string? detail)
    {
        State = state;
        StateChanged?.Invoke(state, detail);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        if (_connection is not null)
        {
            try
            {
                await _connection.DisposeAsync();
            }
            catch
            {
                // Rien à faire.
            }
        }

        _gate.Dispose();
    }
}
