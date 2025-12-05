using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilitaryCharity.Application.Donations.Commands.CreateDonationPayment;

namespace MilitaryCharity.Api.Controllers;

[ApiController]
[Route("api/donations")]
public sealed class DonationsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreatePayment(
        [FromBody] CreateDonationPaymentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        
        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }
}

