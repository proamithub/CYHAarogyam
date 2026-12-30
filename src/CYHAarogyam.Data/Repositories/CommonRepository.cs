using System.Data;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

/// <summary>
/// Stored-procedure repository for home dashboard, settings, categories, FAQs, and global search.
/// </summary>
public sealed class CommonRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), ICommonRepository
{
    public async Task<bool> CheckDatabaseAsync()
    {
        var result = await QueryFirstOrDefaultAsync<HealthRow>("dbo.usp_System_HealthCheck");
        return result?.IsHealthy == true;
    }

    public async Task<Dictionary<string, string>> GetSiteSettingsAsync()
    {
        var rows = await QueryAsync<SiteSettingDto>("dbo.usp_SiteSetting_GetAll");
        return rows.ToDictionary(x => x.SettingKey, x => x.SettingValue, StringComparer.OrdinalIgnoreCase);
    }

    public Task<IReadOnlyList<CategoryDto>> GetCategoriesByModuleAsync(string moduleType) =>
        QueryAsync<CategoryDto>("dbo.usp_Category_GetByModule", new { ModuleType = moduleType });

    public Task<IReadOnlyList<FaqItemDto>> GetFaqsByModuleAsync(string moduleType, int? referenceId = null) =>
        QueryAsync<FaqItemDto>("dbo.usp_Faq_GetByModule", new { ModuleType = moduleType, ReferenceId = referenceId });

    public Task<HomeDashboardDto> GetHomeDashboardDataAsync() =>
        QueryMultipleAsync("dbo.usp_Home_GetDashboardData", async reader =>
        {
            var settings = (await reader.ReadAsync<SiteSettingDto>())
                .ToDictionary(x => x.SettingKey, x => x.SettingValue, StringComparer.OrdinalIgnoreCase);
            var topTreatments = (await reader.ReadAsync<TreatmentSummaryDto>()).ToList();
            var dailyTherapies = (await reader.ReadAsync<TherapySummaryDto>()).ToList();
            var testimonials = (await reader.ReadAsync<TestimonialDto>()).ToList();
            var latestBlogs = (await reader.ReadAsync<BlogPostSummaryDto>()).ToList();
            var faqs = (await reader.ReadAsync<FaqItemDto>()).ToList();

            return new HomeDashboardDto
            {
                Settings = settings,
                TopTreatments = topTreatments,
                DailyTherapies = dailyTherapies,
                Testimonials = testimonials,
                LatestBlogs = latestBlogs,
                Faqs = faqs
            };
        });

    public Task<IReadOnlyList<GlobalSearchItemDto>> GlobalSearchAsync(string query, int maxPerGroup = 5) =>
        QueryAsync<GlobalSearchItemDto>("dbo.usp_Global_Search", new { Query = query, MaxPerGroup = maxPerGroup });

    private sealed class HealthRow
    {
        public bool IsHealthy { get; set; }
    }
}
