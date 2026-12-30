using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class DoctorService(IUnitOfWork unitOfWork, FallbackRunner fallback) : IDoctorService
{
    public Task<PagedResult<DoctorDto>> GetDoctorsAsync(
        string? searchTerm,
        string? city,
        int pageNumber = 1,
        int pageSize = 12) =>
        fallback.RunAsync(
            () => unitOfWork.Doctors.GetListAsync(searchTerm, city, pageNumber, pageSize),
            () =>
            {
                var items = SampleFallbackData.Doctors()
                    .Where(d => string.IsNullOrWhiteSpace(city) || d.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                    .Where(d => string.IsNullOrWhiteSpace(searchTerm) ||
                                d.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                d.Slug.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                d.Specialization.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return new PagedResult<DoctorDto> { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = pageSize };
            });

    public Task<DoctorDto?> GetDoctorBySlugAsync(string slug) =>
        string.IsNullOrWhiteSpace(slug)
            ? Task.FromResult<DoctorDto?>(null)
            : fallback.RunAsync(
                () => unitOfWork.Doctors.GetBySlugAsync(slug.Trim()),
                () => SampleFallbackData.Doctors().FirstOrDefault(d => d.Slug.Equals(slug.Trim(), StringComparison.OrdinalIgnoreCase)));
}
