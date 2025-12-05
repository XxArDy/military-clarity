using MediatR;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Upload.Commands.UploadImage;

public sealed class UploadImageCommandHandler(
    IFileUploadService fileUploadService) : IRequestHandler<UploadImageCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UploadImageCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var fileUrl = await fileUploadService.UploadImageAsync(
                request.FileStream,
                request.FileName,
                request.FileSize,
                cancellationToken);

            return Result<string>.Success(fileUrl);
        }
        catch (ArgumentException ex)
        {
            return Result<string>.Failure(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<string>.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result<string>.Failure("Помилка завантаження файлу.");
        }
    }
}

