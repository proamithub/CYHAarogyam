using System.Data;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

public sealed class BlogRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), IBlogRepository
{
    public Task<PagedResult<BlogPostSummaryDto>> GetListAsync(
        string? categorySlug,
        string? languageCode,
        string? searchTerm,
        int pageNumber,
        int pageSize) =>
        QueryPagedAsync<BlogPostSummaryDto>(
            "dbo.usp_Blog_GetList",
            new
            {
                CategorySlug = categorySlug,
                LanguageCode = languageCode,
                SearchTerm = searchTerm,
                PageNumber = pageNumber,
                PageSize = pageSize
            },
            pageNumber,
            pageSize);

    public Task<BlogDetailPageDto?> GetBySlugAsync(string slug) =>
        QueryMultipleAsync<BlogDetailPageDto?>("dbo.usp_Blog_GetBySlug", async reader =>
        {
            var post = await reader.ReadFirstOrDefaultAsync<BlogPostDetailDto>();
            if (post is null)
            {
                return null;
            }

            var related = (await reader.ReadAsync<BlogPostSummaryDto>()).ToList();

            return new BlogDetailPageDto
            {
                Post = post,
                RelatedPosts = related
            };
        }, new { Slug = slug });
}
