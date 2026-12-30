using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class ConsultationService(IUnitOfWork unitOfWork, FallbackRunner fallback) : IConsultationService
{
    public Task<ConsultationResultDto> BookConsultationAsync(ConsultationCreateDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        request.FullName = request.FullName.Trim();
        request.PhoneNumber = request.PhoneNumber.Trim();
        request.PreferredMode = string.Equals(request.PreferredMode?.Trim(), "Online", StringComparison.OrdinalIgnoreCase)
            ? "Online"
            : "In-Person";
        request.SourceChannel = string.IsNullOrWhiteSpace(request.SourceChannel)
            ? "Web"
            : request.SourceChannel.Trim();

        return fallback.RunAsync(
            () => unitOfWork.Consultations.CreateAsync(request),
            () => new ConsultationResultDto
            {
                Id = 0,
                BookingCode = $"CYH-DEMO-{DateTime.UtcNow:HHmmss}",
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                City = request.City,
                PreferredMode = request.PreferredMode,
                PreferredDate = request.PreferredDate,
                InterestModule = request.InterestModule,
                InterestTitle = request.InterestTitle,
                HealthConcern = request.HealthConcern,
                SourceChannel = request.SourceChannel,
                Status = "DemoPreview",
                CreatedAt = DateTime.UtcNow
            });
    }

    public Task<IReadOnlyList<ConsultationResultDto>> GetRecentConsultationsAsync(int topCount = 50) =>
        fallback.RunAsync(
            () => unitOfWork.Consultations.GetRecentAsync(topCount),
            SampleFallbackData.SampleLeads);
}
