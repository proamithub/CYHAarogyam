using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class BlogService(IUnitOfWork unitOfWork, FallbackRunner fallback) : IBlogService
{
    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync() =>
        fallback.RunAsync(
            () => unitOfWork.Common.GetCategoriesByModuleAsync(ModuleTypes.Blog),
            () => SampleFallbackData.Categories(ModuleTypes.Blog));

    public Task<PagedResult<BlogPostSummaryDto>> GetPostsAsync(
        string? categorySlug,
        string? languageCode,
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 12) =>
        fallback.RunAsync(
            () => unitOfWork.Blogs.GetListAsync(categorySlug, languageCode, searchTerm, pageNumber, pageSize),
            () =>
            {
                var items = SampleFallbackData.Blogs()
                    .Where(b => string.IsNullOrWhiteSpace(categorySlug) || b.CategorySlug.Equals(categorySlug, StringComparison.OrdinalIgnoreCase))
                    .Where(b => string.IsNullOrWhiteSpace(languageCode) || b.LanguageCode.Equals(languageCode, StringComparison.OrdinalIgnoreCase))
                    .Where(b => string.IsNullOrWhiteSpace(searchTerm) || b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || b.Excerpt.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return new PagedResult<BlogPostSummaryDto> { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = pageSize };
            });

    public Task<BlogDetailPageDto?> GetPostDetailAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return Task.FromResult<BlogDetailPageDto?>(null);

        return fallback.RunAsync(
            () => unitOfWork.Blogs.GetBySlugAsync(slug.Trim()),
            () =>
            {
                var match = SampleFallbackData.Blogs().FirstOrDefault(b => b.Slug.Equals(slug.Trim(), StringComparison.OrdinalIgnoreCase));
                if (match is null) return null;
                return new BlogDetailPageDto
                {
                    Post = new BlogPostDetailDto
                    {
                        Id = match.Id, CategoryId = match.CategoryId, CategoryName = match.CategoryName, CategorySlug = match.CategorySlug,
                        Title = match.Title, Slug = match.Slug, LanguageCode = match.LanguageCode, Excerpt = match.Excerpt,
                        ContentHtml = $"<h2 id=\"overview\">Overview</h2><p>{match.Excerpt}</p>",
                        AuthorName = match.AuthorName, PublishedDate = match.PublishedDate, ReadMinutes = match.ReadMinutes, ImageUrl = match.ImageUrl
                    },
                    RelatedPosts = SampleFallbackData.Blogs().Where(b => b.Id != match.Id).ToList()
                };
            });
    }
}
