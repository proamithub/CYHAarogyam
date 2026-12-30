using System.Data;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

/// <summary>
/// Stored-procedure-only repository for all Admin Authentication, Dashboard, and CRUD modules.
/// </summary>
public sealed class AdminRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), IAdminRepository
{
    public async Task<int> CountAdminsAsync() =>
        await ExecuteScalarAsync<int>("dbo.usp_Admin_Auth_CountUsers");

    public Task<AdminUserDto?> GetAdminByEmailAsync(string email) =>
        QueryFirstOrDefaultAsync<AdminUserDto>("dbo.usp_Admin_Auth_GetByEmail", new { Email = email });

    public Task<AdminUserDto?> GetAdminByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminUserDto>("dbo.usp_Admin_Auth_GetById", new { Id = id });

    public async Task<AdminUserDto> RegisterAdminAsync(
        string fullName,
        string email,
        string? phoneNumber,
        string passwordHash,
        string role,
        bool isActive)
    {
        var user = await QueryFirstOrDefaultAsync<AdminUserDto>("dbo.usp_Admin_Auth_Register", new
        {
            FullName = fullName,
            Email = email,
            PhoneNumber = phoneNumber,
            PasswordHash = passwordHash,
            Role = role,
            IsActive = isActive
        });

        return user ?? throw new InvalidOperationException("Failed to register admin user.");
    }

    public Task RecordAdminLoginAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Auth_RecordLogin", new { Id = id });

    public Task UpdateAdminPasswordAsync(int id, string passwordHash) =>
        ExecuteAsync("dbo.usp_Admin_Auth_UpdatePassword", new { Id = id, PasswordHash = passwordHash });

    public Task<IReadOnlyList<AdminUserDto>> GetAdminUsersAsync() =>
        QueryAsync<AdminUserDto>("dbo.usp_Admin_Users_GetList");

    public Task UpdateAdminUserStatusAndRoleAsync(int id, string role, bool isActive) =>
        ExecuteAsync("dbo.usp_Admin_Users_UpdateStatusAndRole", new { Id = id, Role = role, IsActive = isActive });

    public Task<AdminDashboardDto> GetDashboardSummaryAsync() =>
        QueryMultipleAsync("dbo.usp_Admin_GetDashboardSummary", async reader =>
        {
            var stats = await reader.ReadFirstOrDefaultAsync<AdminDashboardStatsDto>() ?? new AdminDashboardStatsDto();
            var recentLeads = (await reader.ReadAsync<ConsultationResultDto>()).ToList();

            return new AdminDashboardDto
            {
                Stats = stats,
                RecentLeads = recentLeads
            };
        });

    public Task<PagedResult<ConsultationResultDto>> GetLeadsAsync(
        string? status,
        string? preferredMode,
        string? sourceChannel,
        string? searchTerm,
        int pageNumber,
        int pageSize) =>
        QueryPagedAsync<ConsultationResultDto>(
            "dbo.usp_Admin_Consultation_GetList",
            new
            {
                Status = status,
                PreferredMode = preferredMode,
                SourceChannel = sourceChannel,
                SearchTerm = searchTerm,
                PageNumber = pageNumber,
                PageSize = pageSize
            },
            pageNumber,
            pageSize);

    public Task UpdateLeadStatusAsync(int id, string status, string? adminNotes) =>
        ExecuteAsync("dbo.usp_Admin_Consultation_UpdateStatus", new { Id = id, Status = status, AdminNotes = adminNotes });

    public Task DeleteLeadAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Consultation_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(string? moduleType = null) =>
        QueryAsync<AdminCategoryDto>("dbo.usp_Admin_Category_GetList", new { ModuleType = moduleType });

    public Task<AdminCategoryDto?> GetCategoryByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminCategoryDto>("dbo.usp_Admin_Category_GetById", new { Id = id });

    public Task<int> SaveCategoryAsync(AdminCategoryDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Category_Save", new
        {
            model.Id,
            model.ModuleType,
            model.Name,
            model.Slug,
            model.Description,
            model.DisplayOrder,
            model.IsActive
        });

    public Task DeleteCategoryAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Category_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminTherapyListItemDto>> GetTherapiesAsync(string? searchTerm = null) =>
        QueryAsync<AdminTherapyListItemDto>("dbo.usp_Admin_Therapy_GetList", new { SearchTerm = searchTerm });

    public Task<AdminTherapySaveDto?> GetTherapyByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminTherapySaveDto>("dbo.usp_Admin_Therapy_GetById", new { Id = id });

    public Task<int> SaveTherapyAsync(AdminTherapySaveDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Therapy_Save", new
        {
            model.Id,
            model.CategoryId,
            model.Title,
            model.Slug,
            model.ShortSummary,
            model.Description,
            model.HowItIsDone,
            model.Suitability,
            model.Precautions,
            model.Benefits,
            model.PricePerSitting,
            model.DurationText,
            model.ImageUrl,
            model.IconKey,
            model.IsFeaturedDaily,
            model.DisplayOrder,
            model.IsActive
        });

    public Task DeleteTherapyAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Therapy_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminTreatmentListItemDto>> GetTreatmentsAsync(string? searchTerm = null) =>
        QueryAsync<AdminTreatmentListItemDto>("dbo.usp_Admin_Treatment_GetList", new { SearchTerm = searchTerm });

    public Task<AdminTreatmentSaveDto?> GetTreatmentByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminTreatmentSaveDto>("dbo.usp_Admin_Treatment_GetById", new { Id = id });

    public Task<int> SaveTreatmentAsync(AdminTreatmentSaveDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Treatment_Save", new
        {
            model.Id,
            model.CategoryId,
            model.Title,
            model.Slug,
            model.ShortSummary,
            model.SymptomsOverview,
            model.TreatmentApproach,
            model.DietAndLifestyle,
            model.StartingPrice,
            model.ImageUrl,
            model.IsFeaturedTop,
            model.DisplayOrder,
            model.IsActive
        });

    public Task DeleteTreatmentAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Treatment_Delete", new { Id = id });

    public Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync() =>
        QueryAsync<DoctorDto>("dbo.usp_Admin_Doctor_GetList");

    public Task<AdminDoctorSaveDto?> GetDoctorByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminDoctorSaveDto>("dbo.usp_Admin_Doctor_GetById", new { Id = id });

    public Task<int> SaveDoctorAsync(AdminDoctorSaveDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Doctor_Save", new
        {
            model.Id,
            model.FullName,
            model.Slug,
            model.Qualification,
            model.Specialization,
            model.City,
            model.ExperienceYears,
            model.Bio,
            model.ConsultationTiming,
            model.PhotoUrl,
            model.IsFeatured,
            model.DisplayOrder,
            model.IsActive
        });

    public Task DeleteDoctorAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Doctor_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminBlogListItemDto>> GetBlogsAsync(string? searchTerm = null) =>
        QueryAsync<AdminBlogListItemDto>("dbo.usp_Admin_Blog_GetList", new { SearchTerm = searchTerm });

    public Task<AdminBlogSaveDto?> GetBlogByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminBlogSaveDto>("dbo.usp_Admin_Blog_GetById", new { Id = id });

    public Task<int> SaveBlogAsync(AdminBlogSaveDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Blog_Save", new
        {
            model.Id,
            model.CategoryId,
            model.Title,
            model.Slug,
            model.LanguageCode,
            model.Excerpt,
            model.AtAGlance,
            model.ContentHtml,
            model.AuthorName,
            model.PublishedDate,
            model.ReadMinutes,
            model.ImageUrl,
            model.IsEditorsPick,
            model.IsFeaturedHome,
            model.IsActive
        });

    public Task DeleteBlogAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Blog_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminTestimonialSaveDto>> GetTestimonialsAsync() =>
        QueryAsync<AdminTestimonialSaveDto>("dbo.usp_Admin_Testimonial_GetList");

    public Task<AdminTestimonialSaveDto?> GetTestimonialByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminTestimonialSaveDto>("dbo.usp_Admin_Testimonial_GetById", new { Id = id });

    public Task<int> SaveTestimonialAsync(AdminTestimonialSaveDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Testimonial_Save", new
        {
            model.Id,
            model.PatientName,
            model.ConditionTreated,
            model.Rating,
            model.ReviewText,
            model.SourcePlatform,
            model.ReviewDateLabel,
            model.IsFeaturedHome,
            model.DisplayOrder,
            model.IsActive
        });

    public Task DeleteTestimonialAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Testimonial_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminProductListItemDto>> GetProductsAsync() =>
        QueryAsync<AdminProductListItemDto>("dbo.usp_Admin_Product_GetList");

    public Task<AdminProductSaveDto?> GetProductByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminProductSaveDto>("dbo.usp_Admin_Product_GetById", new { Id = id });

    public Task<int> SaveProductAsync(AdminProductSaveDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Product_Save", new
        {
            model.Id,
            model.CategoryId,
            model.Name,
            model.Slug,
            model.ShortSummary,
            model.Description,
            model.KeyIngredients,
            model.DosageNote,
            model.Price,
            model.Mrp,
            model.PackSize,
            model.ImageUrl,
            model.InStock,
            model.DisplayOrder,
            model.IsActive
        });

    public Task DeleteProductAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Product_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminFaqSaveDto>> GetFaqsAsync(string? moduleType = null) =>
        QueryAsync<AdminFaqSaveDto>("dbo.usp_Admin_Faq_GetList", new { ModuleType = moduleType });

    public Task<AdminFaqSaveDto?> GetFaqByIdAsync(int id) =>
        QueryFirstOrDefaultAsync<AdminFaqSaveDto>("dbo.usp_Admin_Faq_GetById", new { Id = id });

    public Task<int> SaveFaqAsync(AdminFaqSaveDto model) =>
        ExecuteScalarAsync<int>("dbo.usp_Admin_Faq_Save", new
        {
            model.Id,
            model.ModuleType,
            model.ReferenceId,
            model.Question,
            model.Answer,
            model.DisplayOrder,
            model.IsActive
        });

    public Task DeleteFaqAsync(int id) =>
        ExecuteAsync("dbo.usp_Admin_Faq_Delete", new { Id = id });

    public Task<IReadOnlyList<AdminSiteSettingDto>> GetSiteSettingsAsync() =>
        QueryAsync<AdminSiteSettingDto>("dbo.usp_Admin_SiteSetting_GetList");

    public Task SaveSiteSettingAsync(string settingKey, string settingValue) =>
        ExecuteAsync("dbo.usp_Admin_SiteSetting_Save", new { SettingKey = settingKey, SettingValue = settingValue });
}
