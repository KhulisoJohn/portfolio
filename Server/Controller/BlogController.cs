
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Services;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogService _blogService;

    public BlogController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    // ============================================================
    // PUBLIC ENDPOINTS
    // ============================================================

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<BlogPostSummaryDto>>> GetAll()
    {
        var posts = await _blogService.GetPublishedPostsAsync();

        return Ok(posts);
    }

    [AllowAnonymous]
    [HttpGet("{slug}")]
    public async Task<ActionResult<BlogPostDetailDto>> GetBySlug(
        string slug)
    {
        var post = await _blogService.GetPostBySlugAsync(slug);

        if (post is null)
        {
            return NotFound(new
            {
                message = "Post not found."
            });
        }

        return Ok(post);
    }

    // ============================================================
    // ADMIN ENDPOINTS
    // ============================================================

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<ActionResult<List<BlogPostSummaryDto>>>
        GetAllForAdmin()
    {
        var posts = await _blogService.GetAllPostsForAdminAsync();

        return Ok(posts);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<BlogPostDetailDto>> Create(
        [FromForm] BlogPostCreateDto dto)
    {
        var authorId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        var authorName = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(authorId) ||
            string.IsNullOrWhiteSpace(authorName))
        {
            return Forbid();
        }

        var created = await _blogService.CreatePostAsync(
            dto,
            authorId,
            authorName);

        return StatusCode(
            StatusCodes.Status201Created,
            created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<BlogPostDetailDto>> Update(
        string id,
        [FromForm] BlogPostUpdateDto dto)
    {
        var updated = await _blogService.UpdatePostAsync(
            id,
            dto);

        if (updated is null)
        {
            return NotFound(new
            {
                message = "Post not found."
            });
        }

        return Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/publish")]
    public async Task<ActionResult<BlogPostDetailDto>> Publish(
        string id)
    {
        var published = await _blogService.PublishPostAsync(id);

        if (published is null)
        {
            return NotFound(new
            {
                message = "Post not found."
            });
        }

        return Ok(published);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/unpublish")]
    public async Task<ActionResult<BlogPostDetailDto>> Unpublish(
        string id)
    {
        var unpublished = await _blogService.UnpublishPostAsync(id);

        if (unpublished is null)
        {
            return NotFound(new
            {
                message = "Post not found."
            });
        }

        return Ok(unpublished);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _blogService.DeletePostAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Post not found."
            });
        }

        return NoContent();
    }
}
