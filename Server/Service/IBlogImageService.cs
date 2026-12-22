
using Microsoft.AspNetCore.Http;

namespace Server.Services;

public interface IBlogImageService
{
    Task<string> UploadAsync(
        IFormFile image,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string? imageUrl);
}
