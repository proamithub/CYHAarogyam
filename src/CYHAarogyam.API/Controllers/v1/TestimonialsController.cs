using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/testimonials")]
public sealed class TestimonialsController(ITestimonialService testimonialService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TestimonialDto>>>> GetList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        Success(await testimonialService.GetTestimonialsAsync(page, pageSize));
}
