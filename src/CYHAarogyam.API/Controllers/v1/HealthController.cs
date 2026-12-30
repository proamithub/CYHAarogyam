using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

/// <summary>
/// Versioned health endpoint for verifying API, shared services, and SQL Stored Procedure readiness.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public sealed class HealthController(ISystemHealthService healthService) : ControllerBase
{
    [HttpGet]
    public ActionResult<ApiResponse<SystemHealthDto>> Get()
    {
        var status = healthService.GetStatus();
        return Ok(ApiResponse<SystemHealthDto>.Ok(status, "CYHAarogyam API is running."));
    }

    [HttpGet("db")]
    public async Task<ActionResult<ApiResponse<SystemHealthDto>>> GetDatabaseHealth()
    {
        var status = await healthService.CheckLiveHealthAsync();
        return status.DatabaseConfigured
            ? Ok(ApiResponse<SystemHealthDto>.Ok(status, "SQL Server Stored Procedures connected."))
            : StatusCode(503, ApiResponse<SystemHealthDto>.Fail("SQL Server connection unavailable."));
    }
}
