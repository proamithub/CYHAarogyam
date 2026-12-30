using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Services;

/// <summary>
/// Shared health check service contract used by both Web and API.
/// </summary>
public interface ISystemHealthService
{
    SystemHealthDto GetStatus();
    Task<SystemHealthDto> CheckLiveHealthAsync();
}
