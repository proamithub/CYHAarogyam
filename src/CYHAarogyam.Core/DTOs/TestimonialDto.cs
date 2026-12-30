namespace CYHAarogyam.Core.DTOs;

public sealed class TestimonialDto
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? ConditionTreated { get; set; }
    public byte Rating { get; set; } = 5;
    public string ReviewText { get; set; } = string.Empty;
    public string SourcePlatform { get; set; } = "Google";
    public string? ReviewDateLabel { get; set; }
    public bool IsFeaturedHome { get; set; }
    public int DisplayOrder { get; set; }
}
