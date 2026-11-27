using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SocietyManager.Services;

public sealed class OrganizationLogoStorage(
    IWebHostEnvironment environment,
    ILogger<OrganizationLogoStorage> logger)
{
    private const long MaximumFileSize = 2 * 1024 * 1024;
    private const string RelativeDirectory = "/uploads/organizations";

    public async Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        var extension = await GetValidatedExtensionAsync(file, cancellationToken);
        var webRootPath = string.IsNullOrWhiteSpace(environment.WebRootPath)
            ? Path.Combine(environment.ContentRootPath, "wwwroot")
            : environment.WebRootPath;
        var directory = Path.Combine(webRootPath, "uploads", "organizations");
        Directory.CreateDirectory(directory);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var destination = Path.Combine(directory, fileName);
        await using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(output, cancellationToken);
        }

        return $"{RelativeDirectory}/{fileName}";
    }

    public async Task<string?> ValidateAsync(IFormFile? file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            return null;

        try
        {
            await GetValidatedExtensionAsync(file, cancellationToken);
            return null;
        }
        catch (InvalidDataException exception)
        {
            return exception.Message;
        }
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)
            || !relativePath.StartsWith(RelativeDirectory + "/", StringComparison.Ordinal)
            || relativePath.Contains("..", StringComparison.Ordinal))
            return;

        var fileName = relativePath[(RelativeDirectory.Length + 1)..];
        if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return;

        var webRootPath = string.IsNullOrWhiteSpace(environment.WebRootPath)
            ? Path.Combine(environment.ContentRootPath, "wwwroot")
            : environment.WebRootPath;
        var path = Path.Combine(webRootPath, "uploads", "organizations", fileName);
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (IOException exception)
        {
            logger.LogWarning(exception, "Could not delete the replaced organization logo {LogoPath}.", relativePath);
        }
        catch (UnauthorizedAccessException exception)
        {
            logger.LogWarning(exception, "Could not delete the replaced organization logo {LogoPath}.", relativePath);
        }
    }

    private static async Task<string> GetValidatedExtensionAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length is <= 0 or > MaximumFileSize)
            throw new InvalidDataException("Choose a logo image smaller than 2 MB.");

        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var bytesRead = await stream.ReadAsync(header, cancellationToken);

        if (bytesRead >= 8
            && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
            return ".png";

        if (bytesRead >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff)
            return ".jpg";

        if (bytesRead >= 12
            && header.AsSpan(0, 4).SequenceEqual("RIFF"u8)
            && header.AsSpan(8, 4).SequenceEqual("WEBP"u8))
            return ".webp";

        throw new InvalidDataException("Upload a PNG, JPEG, or WebP image.");
    }
}
