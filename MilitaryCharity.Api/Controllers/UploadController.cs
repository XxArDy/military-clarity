using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilitaryCharity.Application.Upload.Commands.UploadImage;

namespace MilitaryCharity.Api.Controllers;

[ApiController]
[Route("api/upload")]
[Authorize]
public sealed class UploadController(ISender sender) : ControllerBase
{
    [HttpPost("image")]
    public async Task<IActionResult> UploadImage(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { error = "Файл не вибрано." });
        }

        var command = new UploadImageCommand(file.OpenReadStream(), file.FileName, file.Length);
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { url = result.Value });
    }
}

