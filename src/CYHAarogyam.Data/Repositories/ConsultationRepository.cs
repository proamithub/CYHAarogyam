using System.Data;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

public sealed class ConsultationRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), IConsultationRepository
{
    public async Task<ConsultationResultDto> CreateAsync(ConsultationCreateDto request)
    {
        var created = await QueryFirstOrDefaultAsync<ConsultationResultDto>("dbo.usp_Consultation_Create", new
        {
            request.FullName,
            request.PhoneNumber,
            request.Email,
            request.City,
            request.PreferredMode,
            request.PreferredDate,
            request.InterestModule,
            request.InterestTitle,
            request.HealthConcern,
            request.SourceChannel
        });

        return created ?? throw new InvalidOperationException("Failed to create consultation booking via stored procedure.");
    }

    public Task<IReadOnlyList<ConsultationResultDto>> GetRecentAsync(int topCount = 50) =>
        QueryAsync<ConsultationResultDto>("dbo.usp_Consultation_GetRecent", new { TopCount = topCount });
}
