using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

/// <summary>
/// Stored-procedure repository powering Admin Authentication, Dashboard, and full CRUD.
/// </summary>
public interface IAdminRepository
{
    // Auth & Users
    Task<int> CountAdminsAsync();
    Task<AdminUserDto?> GetAdminByEmailAsync(string email);
    Task<AdminUserDto?> GetAdminByIdAsync(int id);
    Task<AdminUserDto> RegisterAdminAsync(string fullName, string email, string? phoneNumber, string passwordHash, string role, bool isActive);
    Task RecordAdminLoginAsync(int id);
    Task UpdateAdminPasswordAsync(int id, string passwordHash);
    Task<IReadOnlyList<AdminUserDto>> GetAdminUsersAsync();
    Task UpdateAdminUserStatusAndRoleAsync(int id, string role, bool isActive);

    // Dashboard
    Task<AdminDashboardDto> GetDashboardSummaryAsync();

    // Leads
    Task<PagedResult<ConsultationResultDto>> GetLeadsAsync(string? status, string? preferredMode, string? sourceChannel, string? searchTerm, int pageNumber, int pageSize);
    Task UpdateLeadStatusAsync(int id, string status, string? adminNotes);
    Task DeleteLeadAsync(int id);

    // Categories
    Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(string? moduleType = null);
    Task<AdminCategoryDto?> GetCategoryByIdAsync(int id);
    Task<int> SaveCategoryAsync(AdminCategoryDto model);
    Task DeleteCategoryAsync(int id);

    // Therapies
    Task<IReadOnlyList<AdminTherapyListItemDto>> GetTherapiesAsync(string? searchTerm = null);
    Task<AdminTherapySaveDto?> GetTherapyByIdAsync(int id);
    Task<int> SaveTherapyAsync(AdminTherapySaveDto model);
    Task DeleteTherapyAsync(int id);

    // Treatments
    Task<IReadOnlyList<AdminTreatmentListItemDto>> GetTreatmentsAsync(string? searchTerm = null);
    Task<AdminTreatmentSaveDto?> GetTreatmentByIdAsync(int id);
    Task<int> SaveTreatmentAsync(AdminTreatmentSaveDto model);
    Task DeleteTreatmentAsync(int id);

    // Doctors
    Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync();
    Task<AdminDoctorSaveDto?> GetDoctorByIdAsync(int id);
    Task<int> SaveDoctorAsync(AdminDoctorSaveDto model);
    Task DeleteDoctorAsync(int id);

    // Blogs
    Task<IReadOnlyList<AdminBlogListItemDto>> GetBlogsAsync(string? searchTerm = null);
    Task<AdminBlogSaveDto?> GetBlogByIdAsync(int id);
    Task<int> SaveBlogAsync(AdminBlogSaveDto model);
    Task DeleteBlogAsync(int id);

    // Testimonials
    Task<IReadOnlyList<AdminTestimonialSaveDto>> GetTestimonialsAsync();
    Task<AdminTestimonialSaveDto?> GetTestimonialByIdAsync(int id);
    Task<int> SaveTestimonialAsync(AdminTestimonialSaveDto model);
    Task DeleteTestimonialAsync(int id);

    // Products
    Task<IReadOnlyList<AdminProductListItemDto>> GetProductsAsync();
    Task<AdminProductSaveDto?> GetProductByIdAsync(int id);
    Task<int> SaveProductAsync(AdminProductSaveDto model);
    Task DeleteProductAsync(int id);

    // FAQs
    Task<IReadOnlyList<AdminFaqSaveDto>> GetFaqsAsync(string? moduleType = null);
    Task<AdminFaqSaveDto?> GetFaqByIdAsync(int id);
    Task<int> SaveFaqAsync(AdminFaqSaveDto model);
    Task DeleteFaqAsync(int id);

    // Site Settings
    Task<IReadOnlyList<AdminSiteSettingDto>> GetSiteSettingsAsync();
    Task SaveSiteSettingAsync(string settingKey, string settingValue);
}
