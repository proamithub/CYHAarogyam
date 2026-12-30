using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class HomeService(IUnitOfWork unitOfWork, FallbackRunner fallback) : IHomeService
{
    public Task<HomeDashboardDto> GetDashboardAsync() =>
        fallback.RunAsync(unitOfWork.Common.GetHomeDashboardDataAsync, SampleFallbackData.HomeDashboard);

    public Task<Dictionary<string, string>> GetSiteSettingsAsync() =>
        fallback.RunAsync(unitOfWork.Common.GetSiteSettingsAsync, SampleFallbackData.Settings);
}
