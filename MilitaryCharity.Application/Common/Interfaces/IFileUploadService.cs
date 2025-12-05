namespace MilitaryCharity.Application.Common.Interfaces;

public interface IFileUploadService
{
    Task<string> UploadImageAsync(Stream fileStream, string fileName, long fileSize, CancellationToken cancellationToken);
}

