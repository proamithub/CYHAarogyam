using System.Data;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

public sealed class DoctorRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), IDoctorRepository
{
    public Task<PagedResult<DoctorDto>> GetListAsync(
        string? searchTerm,
        string? city,
        int pageNumber,
        int pageSize) =>
        QueryPagedAsync<DoctorDto>(
            "dbo.usp_Doctor_GetList",
            new { SearchTerm = searchTerm, City = city, PageNumber = pageNumber, PageSize = pageSize },
            pageNumber,
            pageSize);

    public Task<DoctorDto?> GetBySlugAsync(string slug) =>
        QueryFirstOrDefaultAsync<DoctorDto>("dbo.usp_Doctor_GetBySlug", new { Slug = slug });
}
