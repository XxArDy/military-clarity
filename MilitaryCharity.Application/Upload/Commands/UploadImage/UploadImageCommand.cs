using MediatR;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Upload.Commands.UploadImage;

public sealed record UploadImageCommand(
    Stream FileStream,
    string FileName,
    long FileSize) : IRequest<Result<string>>;

