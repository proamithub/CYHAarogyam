using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

/// <summary>
/// Common, dashboard, category, FAQ, site settings, and global search stored-procedure access.
/// </summary>
public interface ICommonRepository
{
    Task<bool> CheckDatabaseAsync();
    Task<Dictionary<string, string>> GetSiteSettingsAsync();
    Task<IReadOnlyList<CategoryDto>> GetCategoriesByModuleAsync(string moduleType);
    Task<IReadOnlyList<FaqItemDto>> GetFaqsByModuleAsync(string moduleType, int? referenceId = null);
    Task<HomeDashboardDto> GetHomeDashboardDataAsync();
    Task<IReadOnlyList<GlobalSearchItemDto>> GlobalSearchAsync(string query, int maxPerGroup = 5);
}
