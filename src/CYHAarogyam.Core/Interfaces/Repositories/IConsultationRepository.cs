using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

public interface IConsultationRepository
{
    Task<ConsultationResultDto> CreateAsync(ConsultationCreateDto request);
    Task<IReadOnlyList<ConsultationResultDto>> GetRecentAsync(int topCount = 50);
}
