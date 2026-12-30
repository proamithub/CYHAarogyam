namespace CYHAarogyam.Core.Common;

public sealed class DataResilienceSettings
{
    public bool EnableSampleFallbackOnDbFailure { get; set; } = true;
}

public sealed class AdminDemoSettings
{
    public string InviteCode { get; set; } = "CYH-ADMIN-2026";
    public bool EnableDemoBypass { get; set; }
    public string DemoEmail { get; set; } = "demo@aarogyamshriayurveda.com";
    public string DemoPassword { get; set; } = "Demo@123";
}
