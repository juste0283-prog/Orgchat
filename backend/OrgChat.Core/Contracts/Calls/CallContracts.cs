namespace OrgChat.Core.Contracts.Calls;

/// <summary>
/// État d'un appel audio entre deux participants d'une conversation privée.
/// Aucun contenu média n'est stocké : seules les métadonnées techniques le sont.
/// </summary>
public class CallDto
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public int InitiatorId { get; set; }
    public string InitiatorName { get; set; } = string.Empty;
    public int CalleeId { get; set; }
    public string CalleeName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // Ringing | Accepted | Rejected | Ended | Failed
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}

/// <summary>
/// Message de signalisation WebRTC relayé entre les deux participants
/// (offre SDP, réponse SDP, candidats ICE). Le serveur ne fait que relayer.
/// </summary>
public class CallSignalDto
{
    public int CallId { get; set; }
    public int FromUserId { get; set; }
    public string Type { get; set; } = string.Empty; // offer | answer | ice
    public string Payload { get; set; } = string.Empty;
}

/// <summary>
/// Charge utile d'un candidat ICE (objet RTCIceCandidate sérialisé en JSON).
/// </summary>
public class CallIceCandidateDto
{
    public string Candidate { get; set; } = string.Empty;
    public string? SdpMid { get; set; }
    public int? SdpMLineIndex { get; set; }
}
