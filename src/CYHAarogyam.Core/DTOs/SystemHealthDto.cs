namespace CYHAarogyam.Core.DTOs;

/// <summary>
/// Basic architecture and platform status DTO for verifying Web/API/Service wiring.
/// </summary>
public class SystemHealthDto
{
    public string Application { get; init; } = "CYHAarogyam";
    public string Status { get; init; } = "Ready";
    public DateTime UtcTimestamp { get; init; } = DateTime.UtcNow;
    public bool DatabaseConfigured { get; init; }
}
