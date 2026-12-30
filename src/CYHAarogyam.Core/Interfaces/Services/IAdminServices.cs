using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Services;

public sealed record AdminActionResult(bool Success, string Message, int? SavedId = null);

public sealed record AdminAuthResult(bool Success, string Message, AdminUserDto? User = null);

public interface IAdminAuthService
{
    Task<bool> NeedsInitialSetupAsync();
    Task<AdminAuthResult> LoginAsync(AdminLoginDto request);
    AdminAuthResult DemoBypassLogin();
    Task<AdminAuthResult> RegisterAsync(AdminRegisterDto request, string? configuredInviteCode);
    Task<AdminActionResult> ChangePasswordAsync(int adminId, AdminChangePasswordDto request);
    Task<IReadOnlyList<AdminUserDto>> GetAdminUsersAsync();
    Task<AdminActionResult> UpdateAdminUserAsync(int targetId, int actingAdminId, string role, bool isActive);
}

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync();

    // Leads
    Task<PagedResult<ConsultationResultDto>> GetLeadsAsync(string? status, string? preferredMode, string? sourceChannel, string? searchTerm, int pageNumber = 1, int pageSize = 20);
    Task<AdminActionResult> UpdateLeadStatusAsync(int id, string status, string? adminNotes);
    Task<AdminActionResult> DeleteLeadAsync(int id);

    // Categories
    Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(string? moduleType = null);
    Task<AdminCategoryDto?> GetCategoryByIdAsync(int id);
    Task<AdminActionResult> SaveCategoryAsync(AdminCategoryDto model);
    Task<AdminActionResult> DeleteCategoryAsync(int id);

    // Therapies
    Task<IReadOnlyList<AdminTherapyListItemDto>> GetTherapiesAsync(string? searchTerm = null);
    Task<AdminTherapySaveDto?> GetTherapyByIdAsync(int id);
    Task<AdminActionResult> SaveTherapyAsync(AdminTherapySaveDto model);
    Task<AdminActionResult> DeleteTherapyAsync(int id);

    // Treatments
    Task<IReadOnlyList<AdminTreatmentListItemDto>> GetTreatmentsAsync(string? searchTerm = null);
    Task<AdminTreatmentSaveDto?> GetTreatmentByIdAsync(int id);
    Task<AdminActionResult> SaveTreatmentAsync(AdminTreatmentSaveDto model);
    Task<AdminActionResult> DeleteTreatmentAsync(int id);

    // Doctors
    Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync();
    Task<AdminDoctorSaveDto?> GetDoctorByIdAsync(int id);
    Task<AdminActionResult> SaveDoctorAsync(AdminDoctorSaveDto model);
    Task<AdminActionResult> DeleteDoctorAsync(int id);

    // Blogs
    Task<IReadOnlyList<AdminBlogListItemDto>> GetBlogsAsync(string? searchTerm = null);
    Task<AdminBlogSaveDto?> GetBlogByIdAsync(int id);
    Task<AdminActionResult> SaveBlogAsync(AdminBlogSaveDto model);
    Task<AdminActionResult> DeleteBlogAsync(int id);

    // Testimonials
    Task<IReadOnlyList<AdminTestimonialSaveDto>> GetTestimonialsAsync();
    Task<AdminTestimonialSaveDto?> GetTestimonialByIdAsync(int id);
    Task<AdminActionResult> SaveTestimonialAsync(AdminTestimonialSaveDto model);
    Task<AdminActionResult> DeleteTestimonialAsync(int id);

    // Products
    Task<IReadOnlyList<AdminProductListItemDto>> GetProductsAsync();
    Task<AdminProductSaveDto?> GetProductByIdAsync(int id);
    Task<AdminActionResult> SaveProductAsync(AdminProductSaveDto model);
    Task<AdminActionResult> DeleteProductAsync(int id);

    // FAQs
    Task<IReadOnlyList<AdminFaqSaveDto>> GetFaqsAsync(string? moduleType = null);
    Task<AdminFaqSaveDto?> GetFaqByIdAsync(int id);
    Task<AdminActionResult> SaveFaqAsync(AdminFaqSaveDto model);
    Task<AdminActionResult> DeleteFaqAsync(int id);

    // Settings
    Task<IReadOnlyList<AdminSiteSettingDto>> GetSiteSettingsAsync();
    Task<AdminActionResult> SaveSiteSettingsAsync(Dictionary<string, string> settings);
}
