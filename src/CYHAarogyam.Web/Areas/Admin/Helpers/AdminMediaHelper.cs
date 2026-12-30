using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace CYHAarogyam.Web.Areas.Admin.Helpers;

/// <summary>
/// Saves validated uploaded images safely under wwwroot/uploads/ and lists built-in SVG presets.
/// </summary>
public static class AdminMediaHelper
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".svg"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    public static async Task<(string? Url, string? Error)> SaveUploadedImageAsync(
        IFormFile? file,
        IWebHostEnvironment environment,
        string subFolder)
    {
        if (file is null || file.Length == 0)
        {
            return (null, null);
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return (null, "Image size must be 5 MB or less.");
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            return (null, "Only .jpg, .jpeg, .png, .webp, or .svg images are allowed.");
        }

        var safeFolder = subFolder.Trim().ToLowerInvariant();
        var targetDir = Path.Combine(environment.WebRootPath, "uploads", safeFolder);
        Directory.CreateDirectory(targetDir);

        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return ($"/uploads/{safeFolder}/{fileName}", null);
    }

    public static IReadOnlyList<string> GetPresetImages(IWebHostEnvironment environment, string subFolder)
    {
        var dir = Path.Combine(environment.WebRootPath, "images", subFolder);
        if (!Directory.Exists(dir))
        {
            return [];
        }

        return Directory.GetFiles(dir)
            .Select(Path.GetFileName)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .OrderBy(name => name)
            .Select(name => $"/images/{subFolder}/{name}")
            .ToList();
    }
}
