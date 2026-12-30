using System.ComponentModel.DataAnnotations;

namespace CYHAarogyam.Core.DTOs;

/// <summary>
/// Shared appointment/consultation payload used by Web Modal, Web Page, and Mobile API.
/// </summary>
public sealed class ConsultationCreateDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Please enter a valid name.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(25, MinimumLength = 7, ErrorMessage = "Please enter a valid contact number.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(80)]
    public string? City { get; set; }

    [StringLength(30)]
    public string PreferredMode { get; set; } = "In-Person";

    public DateTime? PreferredDate { get; set; }

    [StringLength(40)]
    public string? InterestModule { get; set; }

    [StringLength(160)]
    public string? InterestTitle { get; set; }

    [StringLength(1000)]
    public string? HealthConcern { get; set; }

    [StringLength(30)]
    public string SourceChannel { get; set; } = "Web";
}

public sealed class ConsultationResultDto
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? City { get; set; }
    public string PreferredMode { get; set; } = string.Empty;
    public DateTime? PreferredDate { get; set; }
    public string? InterestModule { get; set; }
    public string? InterestTitle { get; set; }
    public string? HealthConcern { get; set; }
    public string SourceChannel { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? AdminNotes { get; set; }
    public DateTime CreatedAt { get; set; }
}
