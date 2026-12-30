using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/consultations")]
public sealed class ConsultationsController(IConsultationService consultationService) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ConsultationResultDto>>> Create([FromBody] ConsultationCreateDto request)
    {
        if (string.IsNullOrWhiteSpace(request.SourceChannel) || request.SourceChannel == "Web")
        {
            request.SourceChannel = "MobileApp";
        }

        var created = await consultationService.BookConsultationAsync(request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<ConsultationResultDto>.Ok(created, "Consultation booked successfully."));
    }

    [HttpGet("recent")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ConsultationResultDto>>>> GetRecent([FromQuery] int count = 25) =>
        Success(await consultationService.GetRecentConsultationsAsync(count));
}
