namespace OrgChat.Client.Models;

/// <summary>État d'un appel audio 1:1 (métadonnées uniquement).</summary>
public sealed class CallDto
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public int InitiatorId { get; set; }
    public string InitiatorName { get; set; } = string.Empty;
    public int CalleeId { get; set; }
    public string CalleeName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}

/// <summary>Signalisation WebRTC relayée par le hub (offre/réponse SDP, ICE).</summary>
public sealed class CallSignalDto
{
    public int CallId { get; set; }
    public int FromUserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
}
