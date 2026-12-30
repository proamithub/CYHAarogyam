using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/doctors")]
public sealed class DoctorsController(IDoctorService doctorService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<DoctorDto>>>> GetList(
        [FromQuery] string? search,
        [FromQuery] string? city,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12) =>
        Success(await doctorService.GetDoctorsAsync(search, city, page, pageSize));

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<DoctorDto>>> GetBySlug(string slug) =>
        SuccessOrNotFound(await doctorService.GetDoctorBySlugAsync(slug), "Doctor profile not found.");
}
