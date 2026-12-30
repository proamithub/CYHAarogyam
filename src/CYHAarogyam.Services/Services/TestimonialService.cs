using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class TestimonialService(IUnitOfWork unitOfWork, FallbackRunner fallback) : ITestimonialService
{
    public Task<PagedResult<TestimonialDto>> GetTestimonialsAsync(int pageNumber = 1, int pageSize = 20) =>
        fallback.RunAsync(
            () => unitOfWork.Testimonials.GetListAsync(pageNumber, pageSize),
            () =>
            {
                var items = SampleFallbackData.Testimonials();
                return new PagedResult<TestimonialDto> { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = pageSize };
            });
}
