
using Server.DTOs;

namespace Server.Services;

public interface IBlogService
{
    Task<List<BlogPostSummaryDto>> GetPublishedPostsAsync();

    Task<BlogPostDetailDto?> GetPostBySlugAsync(string slug);

    Task<List<BlogPostSummaryDto>> GetAllPostsForAdminAsync();

    Task<BlogPostDetailDto> CreatePostAsync(
        BlogPostCreateDto dto,
        string authorId,
        string authorName);

    Task<BlogPostDetailDto?> UpdatePostAsync(
        string id,
        BlogPostUpdateDto dto);

    Task<BlogPostDetailDto?> PublishPostAsync(string id);

    Task<BlogPostDetailDto?> UnpublishPostAsync(string id);

    Task<bool> DeletePostAsync(string id);
}
