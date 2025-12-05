using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilitaryCharity.Application.Campaigns.Commands.CloseCampaign;
using MilitaryCharity.Application.Users.Commands.BlockUser;
using MilitaryCharity.Application.Users.Commands.UnblockUser;
using MilitaryCharity.Application.Users.Commands.VerifyUser;
using MilitaryCharity.Application.Users.Queries.GetAllUsers;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public sealed class AdminController(
    ISender sender,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Forbid();
        }

        var users = await sender.Send(new GetAllUsersQuery(), cancellationToken);
        return Ok(users);
    }

    [HttpPost("users/{userId:guid}/verify")]
    public async Task<IActionResult> VerifyUser(Guid userId, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Forbid();
        }

        var result = await sender.Send(new VerifyUserCommand(userId), cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok();
    }

    [HttpPost("users/{userId:guid}/block")]
    public async Task<IActionResult> BlockUser(Guid userId, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Forbid();
        }

        var result = await sender.Send(new BlockUserCommand(userId), cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok();
    }

    [HttpPost("users/{userId:guid}/unblock")]
    public async Task<IActionResult> UnblockUser(Guid userId, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Forbid();
        }

        var result = await sender.Send(new UnblockUserCommand(userId), cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok();
    }

    [HttpPost("campaigns/{campaignId:guid}/close")]
    public async Task<IActionResult> CloseCampaign(Guid campaignId, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAdmin())
        {
            return Forbid();
        }

        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var command = new CloseCampaignCommand(campaignId, userId.Value, true);
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { winnerParticipantId = result.Value });
    }
}

