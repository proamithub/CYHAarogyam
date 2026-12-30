using System.Text.RegularExpressions;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;
using Microsoft.Data.SqlClient;

namespace CYHAarogyam.Services.Services;

/// <summary>
/// Shared admin management service with isolated sample fallback when SQL Server is not yet attached.
/// </summary>
public sealed partial class AdminService(IUnitOfWork unitOfWork, FallbackRunner fallback) : IAdminService
{
    public Task<AdminDashboardDto> GetDashboardAsync() =>
        fallback.RunAsync(unitOfWork.Admin.GetDashboardSummaryAsync, () => new AdminDashboardDto
        {
            Stats = new AdminDashboardStatsDto
            {
                TotalLeads = 2,
                PendingLeads = 1,
                ConfirmedLeads = 1,
                TodayLeads = 1,
                MobileLeads = 1,
                ActiveTherapies = SampleFallbackData.Therapies().Count,
                TotalTherapies = SampleFallbackData.Therapies().Count,
                ActiveTreatments = SampleFallbackData.Treatments().Count,
                TotalTreatments = SampleFallbackData.Treatments().Count,
                ActiveDoctors = SampleFallbackData.Doctors().Count,
                ActiveBlogs = SampleFallbackData.Blogs().Count,
                HindiBlogs = 1,
                ActiveTestimonials = SampleFallbackData.Testimonials().Count,
                ActiveProducts = SampleFallbackData.Products().Count,
                ActiveFaqs = SampleFallbackData.Faqs().Count,
                ActiveCategories = 5,
                ActiveAdmins = 1
            },
            RecentLeads = SampleFallbackData.SampleLeads()
        });

    public Task<PagedResult<ConsultationResultDto>> GetLeadsAsync(
        string? status,
        string? preferredMode,
        string? sourceChannel,
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 20) =>
        fallback.RunAsync(
            () => unitOfWork.Admin.GetLeadsAsync(status, preferredMode, sourceChannel, searchTerm, pageNumber, pageSize),
            () =>
            {
                var items = SampleFallbackData.SampleLeads()
                    .Where(l => string.IsNullOrWhiteSpace(status) || l.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                    .Where(l => string.IsNullOrWhiteSpace(preferredMode) || l.PreferredMode.Equals(preferredMode, StringComparison.OrdinalIgnoreCase))
                    .Where(l => string.IsNullOrWhiteSpace(sourceChannel) || l.SourceChannel.Equals(sourceChannel, StringComparison.OrdinalIgnoreCase))
                    .Where(l => string.IsNullOrWhiteSpace(searchTerm) || l.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || l.PhoneNumber.Contains(searchTerm))
                    .ToList();
                return new PagedResult<ConsultationResultDto> { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = pageSize };
            });

    public Task<AdminActionResult> UpdateLeadStatusAsync(int id, string status, string? adminNotes)
    {
        var validStatus = LeadStatuses.All.FirstOrDefault(s => string.Equals(s, status, StringComparison.OrdinalIgnoreCase)) ?? "Pending";
        return ExecuteDeleteAsync(() => unitOfWork.Admin.UpdateLeadStatusAsync(id, validStatus, adminNotes), $"Lead status updated to {validStatus}.");
    }

    public Task<AdminActionResult> DeleteLeadAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteLeadAsync(id), "Consultation request deleted.");

    public Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(string? moduleType = null) =>
        fallback.RunAsync<IReadOnlyList<AdminCategoryDto>>(
            () => unitOfWork.Admin.GetCategoriesAsync(moduleType),
            () =>
            {
                string[] modules = string.IsNullOrWhiteSpace(moduleType)
                    ? [ModuleTypes.Therapy, ModuleTypes.Treatment, ModuleTypes.Blog, ModuleTypes.Product]
                    : [moduleType];
                return modules.SelectMany(SampleFallbackData.Categories)
                    .Select(c => new AdminCategoryDto { Id = c.Id, ModuleType = c.ModuleType, Name = c.Name, Slug = c.Slug, DisplayOrder = c.DisplayOrder, IsActive = true })
                    .ToList();
            });

    public Task<AdminCategoryDto?> GetCategoryByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetCategoryByIdAsync(id), () => null);

    public Task<AdminActionResult> SaveCategoryAsync(AdminCategoryDto model)
    {
        model.Slug = NormalizeSlug(model.Slug, model.Name);
        return ExecuteSaveAsync(() => unitOfWork.Admin.SaveCategoryAsync(model), "Category saved successfully.");
    }

    public Task<AdminActionResult> DeleteCategoryAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteCategoryAsync(id), "Category deleted.");

    public Task<IReadOnlyList<AdminTherapyListItemDto>> GetTherapiesAsync(string? searchTerm = null) =>
        fallback.RunAsync<IReadOnlyList<AdminTherapyListItemDto>>(
            () => unitOfWork.Admin.GetTherapiesAsync(searchTerm),
            () => SampleFallbackData.Therapies()
                .Where(t => string.IsNullOrWhiteSpace(searchTerm) || t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .Select(t => new AdminTherapyListItemDto
                {
                    Id = t.Id, CategoryId = t.CategoryId, CategoryName = t.CategoryName, Title = t.Title, Slug = t.Slug,
                    ShortSummary = t.ShortSummary, PricePerSitting = t.PricePerSitting, DurationText = t.DurationText,
                    ImageUrl = t.ImageUrl, IsFeaturedDaily = t.IsFeaturedDaily, DisplayOrder = t.DisplayOrder, IsActive = true
                }).ToList());

    public Task<AdminTherapySaveDto?> GetTherapyByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetTherapyByIdAsync(id), () =>
        {
            var t = SampleFallbackData.Therapies().FirstOrDefault(x => x.Id == id);
            return t is null ? null : new AdminTherapySaveDto
            {
                Id = t.Id, CategoryId = t.CategoryId, Title = t.Title, Slug = t.Slug, ShortSummary = t.ShortSummary,
                Description = t.ShortSummary, PricePerSitting = t.PricePerSitting, DurationText = t.DurationText,
                ImageUrl = t.ImageUrl, IsFeaturedDaily = t.IsFeaturedDaily, DisplayOrder = t.DisplayOrder, IsActive = true
            };
        });

    public Task<AdminActionResult> SaveTherapyAsync(AdminTherapySaveDto model)
    {
        model.Slug = NormalizeSlug(model.Slug, model.Title);
        return ExecuteSaveAsync(() => unitOfWork.Admin.SaveTherapyAsync(model), "Therapy saved successfully.");
    }

    public Task<AdminActionResult> DeleteTherapyAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteTherapyAsync(id), "Therapy deleted.");

    public Task<IReadOnlyList<AdminTreatmentListItemDto>> GetTreatmentsAsync(string? searchTerm = null) =>
        fallback.RunAsync<IReadOnlyList<AdminTreatmentListItemDto>>(
            () => unitOfWork.Admin.GetTreatmentsAsync(searchTerm),
            () => SampleFallbackData.Treatments()
                .Where(t => string.IsNullOrWhiteSpace(searchTerm) || t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .Select(t => new AdminTreatmentListItemDto
                {
                    Id = t.Id, CategoryId = t.CategoryId, CategoryName = t.CategoryName, Title = t.Title, Slug = t.Slug,
                    ShortSummary = t.ShortSummary, StartingPrice = t.StartingPrice, ImageUrl = t.ImageUrl,
                    IsFeaturedTop = t.IsFeaturedTop, DisplayOrder = t.DisplayOrder, IsActive = true
                }).ToList());

    public Task<AdminTreatmentSaveDto?> GetTreatmentByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetTreatmentByIdAsync(id), () =>
        {
            var t = SampleFallbackData.Treatments().FirstOrDefault(x => x.Id == id);
            return t is null ? null : new AdminTreatmentSaveDto
            {
                Id = t.Id, CategoryId = t.CategoryId, Title = t.Title, Slug = t.Slug, ShortSummary = t.ShortSummary,
                TreatmentApproach = t.ShortSummary, StartingPrice = t.StartingPrice, ImageUrl = t.ImageUrl,
                IsFeaturedTop = t.IsFeaturedTop, DisplayOrder = t.DisplayOrder, IsActive = true
            };
        });

    public Task<AdminActionResult> SaveTreatmentAsync(AdminTreatmentSaveDto model)
    {
        model.Slug = NormalizeSlug(model.Slug, model.Title);
        return ExecuteSaveAsync(() => unitOfWork.Admin.SaveTreatmentAsync(model), "Treatment saved successfully.");
    }

    public Task<AdminActionResult> DeleteTreatmentAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteTreatmentAsync(id), "Treatment deleted.");

    public Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync() =>
        fallback.RunAsync(unitOfWork.Admin.GetDoctorsAsync, SampleFallbackData.Doctors);

    public Task<AdminDoctorSaveDto?> GetDoctorByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetDoctorByIdAsync(id), () =>
        {
            var d = SampleFallbackData.Doctors().FirstOrDefault(x => x.Id == id);
            return d is null ? null : new AdminDoctorSaveDto
            {
                Id = d.Id, FullName = d.FullName, Slug = d.Slug, Qualification = d.Qualification,
                Specialization = d.Specialization, City = d.City, ExperienceYears = d.ExperienceYears,
                Bio = d.Bio, ConsultationTiming = d.ConsultationTiming, PhotoUrl = d.PhotoUrl,
                IsFeatured = d.IsFeatured, DisplayOrder = d.DisplayOrder, IsActive = d.IsActive
            };
        });

    public Task<AdminActionResult> SaveDoctorAsync(AdminDoctorSaveDto model)
    {
        model.Slug = NormalizeSlug(model.Slug, model.FullName);
        return ExecuteSaveAsync(() => unitOfWork.Admin.SaveDoctorAsync(model), "Doctor profile saved successfully.");
    }

    public Task<AdminActionResult> DeleteDoctorAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteDoctorAsync(id), "Doctor profile deleted.");

    public Task<IReadOnlyList<AdminBlogListItemDto>> GetBlogsAsync(string? searchTerm = null) =>
        fallback.RunAsync<IReadOnlyList<AdminBlogListItemDto>>(
            () => unitOfWork.Admin.GetBlogsAsync(searchTerm),
            () => SampleFallbackData.Blogs()
                .Where(b => string.IsNullOrWhiteSpace(searchTerm) || b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .Select(b => new AdminBlogListItemDto
                {
                    Id = b.Id, CategoryId = b.CategoryId, CategoryName = b.CategoryName, Title = b.Title, Slug = b.Slug,
                    LanguageCode = b.LanguageCode, AuthorName = b.AuthorName, PublishedDate = b.PublishedDate,
                    ReadMinutes = b.ReadMinutes, ImageUrl = b.ImageUrl, IsEditorsPick = b.IsEditorsPick, IsActive = true
                }).ToList());

    public Task<AdminBlogSaveDto?> GetBlogByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetBlogByIdAsync(id), () =>
        {
            var b = SampleFallbackData.Blogs().FirstOrDefault(x => x.Id == id);
            return b is null ? null : new AdminBlogSaveDto
            {
                Id = b.Id, CategoryId = b.CategoryId, Title = b.Title, Slug = b.Slug, LanguageCode = b.LanguageCode,
                Excerpt = b.Excerpt, ContentHtml = $"<p>{b.Excerpt}</p>", AuthorName = b.AuthorName,
                PublishedDate = b.PublishedDate, ReadMinutes = b.ReadMinutes, ImageUrl = b.ImageUrl,
                IsEditorsPick = b.IsEditorsPick, IsActive = true
            };
        });

    public Task<AdminActionResult> SaveBlogAsync(AdminBlogSaveDto model)
    {
        model.Slug = NormalizeSlug(model.Slug, model.Title);
        if (string.IsNullOrWhiteSpace(model.Slug))
        {
            model.Slug = $"article-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        }

        model.LanguageCode = string.Equals(model.LanguageCode, "hi", StringComparison.OrdinalIgnoreCase) ? "hi" : "en";
        return ExecuteSaveAsync(() => unitOfWork.Admin.SaveBlogAsync(model), "Blog article saved successfully.");
    }

    public Task<AdminActionResult> DeleteBlogAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteBlogAsync(id), "Blog article deleted.");

    public Task<IReadOnlyList<AdminTestimonialSaveDto>> GetTestimonialsAsync() =>
        fallback.RunAsync<IReadOnlyList<AdminTestimonialSaveDto>>(
            unitOfWork.Admin.GetTestimonialsAsync,
            () => SampleFallbackData.Testimonials().Select(t => new AdminTestimonialSaveDto
            {
                Id = t.Id, PatientName = t.PatientName, ConditionTreated = t.ConditionTreated, Rating = t.Rating,
                ReviewText = t.ReviewText, SourcePlatform = t.SourcePlatform, ReviewDateLabel = t.ReviewDateLabel,
                IsFeaturedHome = t.IsFeaturedHome, DisplayOrder = t.DisplayOrder, IsActive = true
            }).ToList());

    public Task<AdminTestimonialSaveDto?> GetTestimonialByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetTestimonialByIdAsync(id), () => null);

    public Task<AdminActionResult> SaveTestimonialAsync(AdminTestimonialSaveDto model) =>
        ExecuteSaveAsync(() => unitOfWork.Admin.SaveTestimonialAsync(model), "Testimonial saved successfully.");

    public Task<AdminActionResult> DeleteTestimonialAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteTestimonialAsync(id), "Testimonial deleted.");

    public Task<IReadOnlyList<AdminProductListItemDto>> GetProductsAsync() =>
        fallback.RunAsync<IReadOnlyList<AdminProductListItemDto>>(
            unitOfWork.Admin.GetProductsAsync,
            () => SampleFallbackData.Products().Select(p => new AdminProductListItemDto
            {
                Id = p.Id, CategoryId = p.CategoryId, CategoryName = p.CategoryName, Name = p.Name, Slug = p.Slug,
                Price = p.Price, Mrp = p.Mrp, PackSize = p.PackSize, ImageUrl = p.ImageUrl,
                InStock = p.InStock, DisplayOrder = p.DisplayOrder, IsActive = true
            }).ToList());

    public Task<AdminProductSaveDto?> GetProductByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetProductByIdAsync(id), () =>
        {
            var p = SampleFallbackData.Products().FirstOrDefault(x => x.Id == id);
            return p is null ? null : new AdminProductSaveDto
            {
                Id = p.Id, CategoryId = p.CategoryId, Name = p.Name, Slug = p.Slug, ShortSummary = p.ShortSummary,
                Description = p.ShortSummary, Price = p.Price, Mrp = p.Mrp, PackSize = p.PackSize,
                ImageUrl = p.ImageUrl, InStock = p.InStock, DisplayOrder = p.DisplayOrder, IsActive = true
            };
        });

    public Task<AdminActionResult> SaveProductAsync(AdminProductSaveDto model)
    {
        model.Slug = NormalizeSlug(model.Slug, model.Name);
        return ExecuteSaveAsync(() => unitOfWork.Admin.SaveProductAsync(model), "Product saved successfully.");
    }

    public Task<AdminActionResult> DeleteProductAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteProductAsync(id), "Product deleted.");

    public Task<IReadOnlyList<AdminFaqSaveDto>> GetFaqsAsync(string? moduleType = null) =>
        fallback.RunAsync<IReadOnlyList<AdminFaqSaveDto>>(
            () => unitOfWork.Admin.GetFaqsAsync(moduleType),
            () => SampleFallbackData.Faqs().Select(f => new AdminFaqSaveDto
            {
                Id = f.Id, ModuleType = f.ModuleType, Question = f.Question, Answer = f.Answer, DisplayOrder = f.DisplayOrder, IsActive = true
            }).ToList());

    public Task<AdminFaqSaveDto?> GetFaqByIdAsync(int id) =>
        fallback.RunAsync(() => unitOfWork.Admin.GetFaqByIdAsync(id), () => null);

    public Task<AdminActionResult> SaveFaqAsync(AdminFaqSaveDto model) =>
        ExecuteSaveAsync(() => unitOfWork.Admin.SaveFaqAsync(model), "FAQ saved successfully.");

    public Task<AdminActionResult> DeleteFaqAsync(int id) =>
        ExecuteDeleteAsync(() => unitOfWork.Admin.DeleteFaqAsync(id), "FAQ deleted.");

    public Task<IReadOnlyList<AdminSiteSettingDto>> GetSiteSettingsAsync() =>
        fallback.RunAsync<IReadOnlyList<AdminSiteSettingDto>>(
            unitOfWork.Admin.GetSiteSettingsAsync,
            () => SampleFallbackData.Settings().Select((kvp, i) => new AdminSiteSettingDto
            {
                Id = i + 1, SettingKey = kvp.Key, SettingValue = kvp.Value, UpdatedAt = DateTime.UtcNow
            }).ToList());

    public async Task<AdminActionResult> SaveSiteSettingsAsync(Dictionary<string, string> settings)
    {
        try
        {
            unitOfWork.BeginTransaction();
            try
            {
                foreach (var kvp in settings)
                {
                    if (!string.IsNullOrWhiteSpace(kvp.Key))
                    {
                        await unitOfWork.Admin.SaveSiteSettingAsync(kvp.Key.Trim(), kvp.Value?.Trim() ?? string.Empty);
                    }
                }

                unitOfWork.Commit();
                return new AdminActionResult(true, "Clinic & website settings updated.");
            }
            catch
            {
                unitOfWork.Rollback();
                throw;
            }
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            return new AdminActionResult(false, "Database not connected — attach SQL Server to save settings permanently.");
        }
    }

    private static async Task<AdminActionResult> ExecuteSaveAsync(Func<Task<int>> saveCall, string successMessage)
    {
        try
        {
            var id = await saveCall();
            return new AdminActionResult(true, successMessage, id);
        }
        catch (SqlException ex) when (ex.Number is 50001 or 50002)
        {
            return new AdminActionResult(false, ex.Message);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            return new AdminActionResult(false, "Database not connected — attach SQL Server to persist changes.");
        }
    }

    private static async Task<AdminActionResult> ExecuteDeleteAsync(Func<Task> deleteCall, string successMessage)
    {
        try
        {
            await deleteCall();
            return new AdminActionResult(true, successMessage);
        }
        catch (SqlException ex) when (ex.Number is 50001 or 50002)
        {
            return new AdminActionResult(false, ex.Message);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            return new AdminActionResult(false, "Database not connected — attach SQL Server to modify records.");
        }
    }

    private static string NormalizeSlug(string? rawSlug, string fallbackTitle)
    {
        var source = string.IsNullOrWhiteSpace(rawSlug) ? fallbackTitle : rawSlug;
        var lower = source.Trim().ToLowerInvariant();
        var hyphenated = SlugInvalidCharsRegex().Replace(lower, "-").Trim('-');
        return MultiHyphenRegex().Replace(hyphenated, "-");
    }

    [GeneratedRegex("[^a-z0-9\\s-]")]
    private static partial Regex SlugInvalidCharsRegex();

    [GeneratedRegex("-{2,}")]
    private static partial Regex MultiHyphenRegex();
}
