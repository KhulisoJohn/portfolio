
using MongoDB.Driver;
using MongoDB.Bson;
using Server.Data;
using Server.DTOs;
using Server.Models;
using System.Text;

namespace Server.Services;

public class BlogService : IBlogService
{
    private readonly PortfolioDbContext _db;
    private readonly IBlogImageService _imageService;

    public BlogService(
        PortfolioDbContext db,
        IBlogImageService imageService)
    {
        _db = db;
        _imageService = imageService;
    }

    // ============================================================
    // PUBLIC OPERATIONS
    // ============================================================

    public async Task<List<BlogPostSummaryDto>> GetPublishedPostsAsync()
    {
        var posts = await _db.BlogPosts
            .Find(p => p.IsPublished)
            .SortByDescending(p => p.PublishedAt)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync();

        return posts.Select(ToSummaryDto).ToList();
    }

    public async Task<BlogPostDetailDto?> GetPostBySlugAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return null;

        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var post = await _db.BlogPosts
            .Find(p => p.Slug == normalizedSlug && p.IsPublished)
            .FirstOrDefaultAsync();

        return post is null ? null : ToDetailDto(post);
    }

    // ============================================================
    // ADMIN OPERATIONS
    // ============================================================

    public async Task<List<BlogPostSummaryDto>> GetAllPostsForAdminAsync()
    {
        var posts = await _db.BlogPosts
            .Find(_ => true)
            .SortByDescending(p => p.UpdatedAt)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync();

        return posts.Select(ToSummaryDto).ToList();
    }

    public async Task<BlogPostDetailDto> CreatePostAsync(
        BlogPostCreateDto dto,
        string authorId,
        string authorName)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(authorId))
            throw new ArgumentException("Author ID is required.");

        if (string.IsNullOrWhiteSpace(authorName))
            throw new ArgumentException("Author name is required.");

        string? uploadedImageUrl = null;

        try
        {
            if (dto.CoverImage is { Length: > 0 })
            {
                uploadedImageUrl = await _imageService.UploadAsync(
                    dto.CoverImage);
            }

            var now = DateTime.UtcNow;

            var slug = await GenerateUniqueSlugAsync(dto.Title);

            var post = new BlogPost
            {
                Title = dto.Title.Trim(),
                Slug = slug,
                Excerpt = dto.Excerpt.Trim(),
                Content = dto.Content,

                CoverImageUrl = uploadedImageUrl,

                Tags = NormalizeTags(dto.Tags),

                AuthorId = authorId,
                AuthorName = authorName.Trim(),

                // New posts are always drafts.
                IsPublished = false,
                PublishedAt = null,

                CreatedAt = now,
                UpdatedAt = null
            };

            await _db.BlogPosts.InsertOneAsync(post);

            return ToDetailDto(post);
        }
        catch
        {
            if (uploadedImageUrl is not null)
                await _imageService.DeleteAsync(uploadedImageUrl);

            throw;
        }
    }

    public async Task<BlogPostDetailDto?> UpdatePostAsync(
        string id,
        BlogPostUpdateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (!ObjectId.TryParse(id, out _))
            return null;

        var existing = await _db.BlogPosts
            .Find(p => p.Id == id)
            .FirstOrDefaultAsync();

        if (existing is null)
            return null;

        string? newImageUrl = null;

        try
        {
            if (dto.CoverImage is { Length: > 0 })
            {
                newImageUrl = await _imageService.UploadAsync(
                    dto.CoverImage);
            }

            var update = Builders<BlogPost>.Update
                .Set(p => p.Title, dto.Title.Trim())
                .Set(p => p.Excerpt, dto.Excerpt.Trim())
                .Set(p => p.Content, dto.Content)
                .Set(p => p.Tags, NormalizeTags(dto.Tags))
                .Set(p => p.UpdatedAt, DateTime.UtcNow);

            // Preserve the existing image unless a replacement is uploaded.
            if (newImageUrl is not null)
            {
                update = update.Set(
                    p => p.CoverImageUrl,
                    newImageUrl);
            }

            if (!string.Equals(
                    existing.Title,
                    dto.Title.Trim(),
                    StringComparison.Ordinal))
            {
                var newSlug = await GenerateUniqueSlugAsync(
                    dto.Title,
                    existing.Id);

                update = update.Set(p => p.Slug, newSlug);
            }

            var options = new FindOneAndUpdateOptions<BlogPost>
            {
                ReturnDocument = ReturnDocument.After
            };

            var updated = await _db.BlogPosts.FindOneAndUpdateAsync(
                p => p.Id == id,
                update,
                options);

            if (updated is null)
            {
                if (newImageUrl is not null)
                    await _imageService.DeleteAsync(newImageUrl);

                return null;
            }

            // Delete the old image only after MongoDB succeeds.
            if (newImageUrl is not null)
            {
                await _imageService.DeleteAsync(
                    existing.CoverImageUrl);
            }

            return ToDetailDto(updated);
        }
        catch
        {
            // If updating fails, remove the newly uploaded image.
            if (newImageUrl is not null)
                await _imageService.DeleteAsync(newImageUrl);

            throw;
        }
    }

    public async Task<BlogPostDetailDto?> PublishPostAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        var now = DateTime.UtcNow;

        var update = Builders<BlogPost>.Update
            .Set(p => p.IsPublished, true)
            .Set(p => p.PublishedAt, now)
            .Set(p => p.UpdatedAt, now);

        var options = new FindOneAndUpdateOptions<BlogPost>
        {
            ReturnDocument = ReturnDocument.After
        };

        var published = await _db.BlogPosts.FindOneAndUpdateAsync(
            p => p.Id == id,
            update,
            options);

        return published is null ? null : ToDetailDto(published);
    }

    public async Task<BlogPostDetailDto?> UnpublishPostAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        var now = DateTime.UtcNow;

        var update = Builders<BlogPost>.Update
            .Set(p => p.IsPublished, false)
            .Set(p => p.PublishedAt, (DateTime?)null)
            .Set(p => p.UpdatedAt, now);

        var options = new FindOneAndUpdateOptions<BlogPost>
        {
            ReturnDocument = ReturnDocument.After
        };

        var unpublished = await _db.BlogPosts.FindOneAndUpdateAsync(
            p => p.Id == id,
            update,
            options);

        return unpublished is null ? null : ToDetailDto(unpublished);
    }

    public async Task<bool> DeletePostAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        var existing = await _db.BlogPosts
            .Find(p => p.Id == id)
            .FirstOrDefaultAsync();

        if (existing is null)
            return false;

        var result = await _db.BlogPosts.DeleteOneAsync(
            p => p.Id == id);

        if (result.DeletedCount == 0)
            return false;

        await _imageService.DeleteAsync(existing.CoverImageUrl);

        return true;
    }

    // ============================================================
    // SLUG GENERATION
    // ============================================================

    private async Task<string> GenerateUniqueSlugAsync(
        string title,
        string? excludeId = null)
    {
        var baseSlug = Slugify(title);

        if (string.IsNullOrWhiteSpace(baseSlug))
        {
            throw new ArgumentException(
                "The title must contain letters or numbers.",
                nameof(title));
        }

        var slug = baseSlug;
        var counter = 1;

        while (true)
        {
            var exists = await _db.BlogPosts
                .Find(p =>
                    p.Slug == slug &&
                    (excludeId == null || p.Id != excludeId))
                .AnyAsync();

            if (!exists)
                return slug;

            slug = $"{baseSlug}-{counter}";
            counter++;
        }
    }

    private static string Slugify(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return string.Empty;

        var lower = title.Trim().ToLowerInvariant();

        var builder = new StringBuilder();

        var lastWasDash = false;

        foreach (var c in lower)
        {
            if (char.IsLetterOrDigit(c))
            {
                builder.Append(c);
                lastWasDash = false;
            }
            else if (!lastWasDash && builder.Length > 0)
            {
                builder.Append('-');
                lastWasDash = true;
            }
        }

        return builder.ToString().Trim('-');
    }

    // ============================================================
    // DATA NORMALIZATION
    // ============================================================

    private static List<string> NormalizeTags(List<string>? tags)
    {
        if (tags is null)
            return new List<string>();

        return tags
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Select(tag => tag.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    // ============================================================
    // DTO MAPPING
    // ============================================================

    private static BlogPostSummaryDto ToSummaryDto(BlogPost post)
    {
        return new BlogPostSummaryDto
        {
            Id = post.Id ?? string.Empty,
            Title = post.Title,
            Slug = post.Slug,
            Excerpt = post.Excerpt,
            CoverImageUrl = post.CoverImageUrl,
            Tags = post.Tags ?? new List<string>(),
            AuthorName = post.AuthorName,
            CreatedAt = post.CreatedAt,
            PublishedAt = post.PublishedAt
        };
    }

    private static BlogPostDetailDto ToDetailDto(BlogPost post)
    {
        return new BlogPostDetailDto
        {
            Id = post.Id ?? string.Empty,
            Title = post.Title,
            Slug = post.Slug,
            Excerpt = post.Excerpt,
            Content = post.Content,
            CoverImageUrl = post.CoverImageUrl,
            Tags = post.Tags ?? new List<string>(),
            AuthorName = post.AuthorName,
            CreatedAt = post.CreatedAt,
            PublishedAt = post.PublishedAt,
            UpdatedAt = post.UpdatedAt
        };
    }
}
