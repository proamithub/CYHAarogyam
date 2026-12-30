using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

public interface ITestimonialRepository
{
    Task<PagedResult<TestimonialDto>> GetListAsync(int pageNumber, int pageSize);
}
