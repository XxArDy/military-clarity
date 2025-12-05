using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Infrastructure.Services;

public sealed class FileUploadService : IFileUploadService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

    private readonly IHostEnvironment _environment;
    private readonly ILogger<FileUploadService> _logger;

    public FileUploadService(IHostEnvironment environment, ILogger<FileUploadService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string> UploadImageAsync(Stream fileStream, string fileName, long fileSize, CancellationToken cancellationToken)
    {
        if (fileStream == null || fileSize == 0)
        {
            throw new ArgumentException("Файл не вибрано.");
        }

        var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(fileExtension))
        {
            throw new ArgumentException("Недопустимий формат файлу. Дозволені: JPG, PNG, GIF, WEBP.");
        }

        if (fileSize > MaxFileSize)
        {
            throw new ArgumentException("Файл занадто великий. Максимальний розмір: 5MB.");
        }

        try
        {
            var contentRootPath = _environment.ContentRootPath;
            var uploadsFolder = Path.Combine(
                contentRootPath,
                "wwwroot",
                "uploads",
                "campaigns");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var outputStream = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(outputStream, cancellationToken);
            }

            var fileUrl = $"/uploads/campaigns/{uniqueFileName}";
            return fileUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file");
            throw new InvalidOperationException("Помилка завантаження файлу.", ex);
        }
    }
}

