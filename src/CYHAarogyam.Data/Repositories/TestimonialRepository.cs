using System.Data;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

public sealed class TestimonialRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), ITestimonialRepository
{
    public Task<PagedResult<TestimonialDto>> GetListAsync(int pageNumber, int pageSize) =>
        QueryPagedAsync<TestimonialDto>(
            "dbo.usp_Testimonial_GetList",
            new { PageNumber = pageNumber, PageSize = pageSize },
            pageNumber,
            pageSize);
}
