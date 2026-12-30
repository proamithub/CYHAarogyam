using System.ComponentModel.DataAnnotations;

namespace CYHAarogyam.Core.DTOs;

public static class AdminRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Staff = "Staff";
}

public static class LeadStatuses
{
    public static readonly string[] All = ["Pending", "Confirmed", "Completed", "Cancelled"];
}

public sealed class AdminUserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = AdminRoles.Staff;
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public sealed class AdminLoginDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public sealed class AdminRegisterDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [StringLength(25)]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? InviteCode { get; set; }
}

public sealed class AdminChangePasswordDto
{
    [Required(ErrorMessage = "Current password is required.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "New password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your new password.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    [DataType(DataType.Password)]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public sealed class AdminDashboardStatsDto
{
    public int TotalLeads { get; set; }
    public int PendingLeads { get; set; }
    public int ConfirmedLeads { get; set; }
    public int TodayLeads { get; set; }
    public int MobileLeads { get; set; }
    public int ActiveTherapies { get; set; }
    public int TotalTherapies { get; set; }
    public int ActiveTreatments { get; set; }
    public int TotalTreatments { get; set; }
    public int ActiveDoctors { get; set; }
    public int ActiveBlogs { get; set; }
    public int HindiBlogs { get; set; }
    public int ActiveTestimonials { get; set; }
    public int ActiveProducts { get; set; }
    public int ActiveFaqs { get; set; }
    public int ActiveCategories { get; set; }
    public int ActiveAdmins { get; set; }
}

public sealed class AdminDashboardDto
{
    public AdminDashboardStatsDto Stats { get; set; } = new();
    public IReadOnlyList<ConsultationResultDto> RecentLeads { get; set; } = [];
}

public sealed class AdminCategoryDto
{
    public int Id { get; set; }

    [Required]
    public string ModuleType { get; set; } = "Therapy";

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(140)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(400)]
    public string? Description { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminTherapyListItemDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public decimal PricePerSitting { get; set; }
    public string DurationText { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsFeaturedDaily { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public sealed class AdminTherapySaveDto
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Short summary is required.")]
    [StringLength(400)]
    public string ShortSummary { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = string.Empty;

    public string? HowItIsDone { get; set; }
    public string? Suitability { get; set; }
    public string? Precautions { get; set; }
    public string? Benefits { get; set; }

    [Range(0, 1000000)]
    public decimal PricePerSitting { get; set; }

    [Required(ErrorMessage = "Duration text is required.")]
    [StringLength(60)]
    public string DurationText { get; set; } = "45 min";

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    [StringLength(60)]
    public string? IconKey { get; set; } = "leaf";

    public bool IsFeaturedDaily { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminTreatmentListItemDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public decimal? StartingPrice { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeaturedTop { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public sealed class AdminTreatmentSaveDto
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Short summary is required.")]
    [StringLength(400)]
    public string ShortSummary { get; set; } = string.Empty;

    public string? SymptomsOverview { get; set; }

    [Required(ErrorMessage = "Treatment approach is required.")]
    public string TreatmentApproach { get; set; } = string.Empty;

    public string? DietAndLifestyle { get; set; }
    public decimal? StartingPrice { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public bool IsFeaturedTop { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminDoctorSaveDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Doctor name is required.")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(170)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Qualification is required.")]
    [StringLength(180)]
    public string Qualification { get; set; } = string.Empty;

    [Required(ErrorMessage = "Specialization is required.")]
    [StringLength(180)]
    public string Specialization { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(80)]
    public string City { get; set; } = "Varanasi";

    [Range(0, 80)]
    public int ExperienceYears { get; set; }

    public string? Bio { get; set; }

    [StringLength(120)]
    public string? ConsultationTiming { get; set; }

    [StringLength(300)]
    public string? PhotoUrl { get; set; }

    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminBlogListItemDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string LanguageCode { get; set; } = "en";
    public string AuthorName { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public int ReadMinutes { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsEditorsPick { get; set; }
    public bool IsFeaturedHome { get; set; }
    public bool IsActive { get; set; }
}

public sealed class AdminBlogSaveDto
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a blog topic.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Article title is required.")]
    [StringLength(250)]
    public string Title { get; set; } = string.Empty;

    [StringLength(220)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string LanguageCode { get; set; } = "en";

    [Required(ErrorMessage = "Excerpt is required.")]
    [StringLength(500)]
    public string Excerpt { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? AtAGlance { get; set; }

    [Required(ErrorMessage = "Article HTML content is required.")]
    public string ContentHtml { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author name is required.")]
    [StringLength(120)]
    public string AuthorName { get; set; } = "Aarogyam Editorial Team";

    [DataType(DataType.Date)]
    public DateTime PublishedDate { get; set; } = DateTime.Today;

    [Range(1, 60)]
    public int ReadMinutes { get; set; } = 5;

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public bool IsEditorsPick { get; set; }
    public bool IsFeaturedHome { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminTestimonialSaveDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient name is required.")]
    [StringLength(120)]
    public string PatientName { get; set; } = string.Empty;

    [StringLength(140)]
    public string? ConditionTreated { get; set; }

    [Range(1, 5)]
    public byte Rating { get; set; } = 5;

    [Required(ErrorMessage = "Review text is required.")]
    [StringLength(1500)]
    public string ReviewText { get; set; } = string.Empty;

    [StringLength(50)]
    public string SourcePlatform { get; set; } = "Google";

    [StringLength(40)]
    public string? ReviewDateLabel { get; set; }

    public bool IsFeaturedHome { get; set; } = true;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminProductListItemDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? Mrp { get; set; }
    public string? PackSize { get; set; }
    public string? ImageUrl { get; set; }
    public bool InStock { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public sealed class AdminProductSaveDto
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Short summary is required.")]
    [StringLength(400)]
    public string ShortSummary { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(500)]
    public string? KeyIngredients { get; set; }

    [StringLength(300)]
    public string? DosageNote { get; set; }

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    public decimal? Mrp { get; set; }

    [StringLength(60)]
    public string? PackSize { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public bool InStock { get; set; } = true;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminFaqSaveDto
{
    public int Id { get; set; }

    [Required]
    public string ModuleType { get; set; } = "Home";

    public int? ReferenceId { get; set; }

    [Required(ErrorMessage = "Question is required.")]
    [StringLength(400)]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "Answer is required.")]
    public string Answer { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class AdminSiteSettingDto
{
    public int Id { get; set; }
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
}
