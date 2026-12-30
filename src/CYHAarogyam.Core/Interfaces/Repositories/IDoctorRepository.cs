using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

public interface IDoctorRepository
{
    Task<PagedResult<DoctorDto>> GetListAsync(string? searchTerm, string? city, int pageNumber, int pageSize);
    Task<DoctorDto?> GetBySlugAsync(string slug);
}
