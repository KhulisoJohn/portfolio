
using Microsoft.AspNetCore.Http;

namespace Server.Services;

public class BlogImageService : IBlogImageService
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    private const string UploadUrl =
        "/uploads/blog/cover-images";

    private readonly string _uploadDirectory;

    public BlogImageService(IWebHostEnvironment environment)
    {
        _uploadDirectory = Path.Combine(
            environment.WebRootPath
                ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
            "uploads",
            "blog",
            "cover-images");

        Directory.CreateDirectory(_uploadDirectory);
    }

    public async Task<string> UploadAsync(
        IFormFile image,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (image.Length <= 0)
            throw new ArgumentException("The uploaded image is empty.");

        if (image.Length > MaxFileSize)
            throw new ArgumentException(
                "The image cannot exceed 5 MB.");

        await using var input = image.OpenReadStream();

        var header = new byte[12];

        var bytesRead = await input.ReadAsync(
            header.AsMemory(0, header.Length),
            cancellationToken);

        var extension = DetectImageExtension(
            header,
            bytesRead);

        if (extension is null)
        {
            throw new ArgumentException(
                "Only valid JPEG, PNG and WebP images are allowed.");
        }

        var fileName =
            $"{Guid.NewGuid():N}{extension}";

        var filePath = Path.Combine(
            _uploadDirectory,
            fileName);

        input.Position = 0;

        try
        {
            await using var output = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous);

            await input.CopyToAsync(
                output,
                cancellationToken);
        }
        catch
        {
            if (File.Exists(filePath))
                File.Delete(filePath);

            throw;
        }

        return $"{UploadUrl}/{fileName}";
    }

    public Task DeleteAsync(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return Task.CompletedTask;

        var normalizedUrl = imageUrl.Replace('\\', '/');

        if (!normalizedUrl.StartsWith(
                UploadUrl + "/",
                StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        var fileName = normalizedUrl[(UploadUrl.Length + 1)..];

        // Only allow a single generated filename.
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Contains('/') ||
            fileName.Contains('\\') ||
            fileName.Contains(".."))
        {
            return Task.CompletedTask;
        }

        var filePath = Path.Combine(
            _uploadDirectory,
            fileName);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }

    private static string? DetectImageExtension(
        byte[] header,
        int length)
    {
        // JPEG
        if (length >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF)
        {
            return ".jpg";
        }

        // PNG
        if (length >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A)
        {
            return ".png";
        }

        // WebP
        if (length >= 12 &&
            header[0] == 'R' &&
            header[1] == 'I' &&
            header[2] == 'F' &&
            header[3] == 'F' &&
            header[8] == 'W' &&
            header[9] == 'E' &&
            header[10] == 'B' &&
            header[11] == 'P')
        {
            return ".webp";
        }

        return null;
    }
}
