using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilitaryCharity.Application.Campaigns.Commands.AddReport;
using MilitaryCharity.Application.Campaigns.Commands.CloseCampaign;
using CreateCampaign = MilitaryCharity.Application.Campaigns.Commands.CreateCampaign;
using UpdateCampaign = MilitaryCharity.Application.Campaigns.Commands.UpdateCampaign;
using MilitaryCharity.Application.Campaigns.Commands.WithdrawFunds;
using MilitaryCharity.Application.Campaigns.Queries.GetAllCampaigns;
using MilitaryCharity.Application.Campaigns.Queries.GetCampaignDetails;
using MilitaryCharity.Application.Campaigns.Queries.GetCampaignReports;
using MilitaryCharity.Application.Campaigns.Queries.GetCampaigns;
using MilitaryCharity.Application.Campaigns.Queries.GetMyCampaigns;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Api.Controllers;

[ApiController]
[Route("api/campaigns")]
public sealed class CampaignsController(
    ISender sender,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetAllCampaignsQuery(page, pageSize), cancellationToken);
        return Ok(result);
    }

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMyCampaigns(CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Unauthorized(new { error = "Користувач не авторизований." });
        }

        var result = await sender.Send(new GetMyCampaignsQuery(userId.Value), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{campaignId:guid}")]
    public async Task<IActionResult> GetById(Guid campaignId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCampaignDetailsQuery(campaignId), cancellationToken);
        
        if (!result.IsSuccess)
        {
            return NotFound(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(
        [FromBody] CreateCampaignRequest request,
        CancellationToken cancellationToken)
    {
        var creatorId = currentUserService.GetUserId();
        if (creatorId is null)
        {
            return Unauthorized(new { error = "Користувач не авторизований." });
        }
        
        var raffles = request.Raffles?.Select(r => new CreateCampaign.RafflePrizeData(
            r.PrizeName,
            r.PrizeDescription,
            r.MinimumAmount,
            r.ImageUrl
        )).ToList();

        var command = new CreateCampaign.CreateCampaignCommand(
            creatorId.Value,
            request.Title,
            request.Description,
            request.TargetAmount,
            request.Currency,
            request.EndsAt,
            request.CoverImageUrl,
            request.CardNumber,
            raffles);

        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return CreatedAtAction(nameof(GetById), new { campaignId = result.Value }, new { id = result.Value });
    }

    [HttpPut("{campaignId:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(
        Guid campaignId,
        [FromBody] UpdateCampaignRequest request,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Unauthorized(new { error = "Користувач не авторизований." });
        }

        var raffles = request.Raffles?.Select(r => new UpdateCampaign.RafflePrizeData(
            r.Id,
            r.PrizeName,
            r.PrizeDescription,
            r.MinimumAmount,
            r.ImageUrl
        )).ToList();

        var command = new UpdateCampaign.UpdateCampaignCommand(
            campaignId,
            request.Title,
            request.Description,
            request.TargetAmount,
            request.Currency,
            request.EndsAt,
            request.CoverImageUrl,
            request.CardNumber,
            raffles);

        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok();
    }

    [HttpPost("{campaignId:guid}/close")]
    [Authorize]
    public async Task<IActionResult> Close(Guid campaignId, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Unauthorized(new { error = "Користувач не авторизований." });
        }

        var isAdmin = currentUserService.IsAdmin();

        var command = new CloseCampaignCommand(campaignId, userId.Value, isAdmin);
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { winnerParticipantId = result.Value });
    }

    [HttpPost("{campaignId:guid}/withdraw")]
    [Authorize]
    public async Task<IActionResult> WithdrawFunds(
        Guid campaignId,
        [FromBody] WithdrawFundsRequest request,
        CancellationToken cancellationToken)
    {
        var command = new WithdrawFundsCommand(campaignId, request.Amount);
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { withdrawalId = result.Value });
    }

    [HttpPost("{campaignId:guid}/reports")]
    [Authorize]
    public async Task<IActionResult> AddReport(
        Guid campaignId,
        [FromBody] AddReportRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddCampaignReportCommand(
            campaignId,
            request.Title,
            request.Description,
            request.ImageUrl,
            request.WithdrawalId);

        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        return CreatedAtAction(nameof(GetById), new { campaignId }, new { id = result.Value });
    }

    [HttpGet("{campaignId:guid}/reports")]
    public async Task<IActionResult> GetReports(Guid campaignId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCampaignReportsQuery(campaignId), cancellationToken);
        return Ok(result);
    }
}

public sealed record WithdrawFundsRequest(decimal Amount);

public sealed record AddReportRequest(
    string Title,
    string Description,
    string? ImageUrl,
    Guid? WithdrawalId);

public sealed record CreateCampaignRequest(
    string Title,
    string Description,
    decimal TargetAmount,
    string Currency,
    DateTimeOffset? EndsAt,
    string? CoverImageUrl,
    string? CardNumber,
    IReadOnlyList<RaffleRequest>? Raffles);

public sealed record UpdateCampaignRequest(
    string Title,
    string Description,
    decimal TargetAmount,
    string Currency,
    DateTimeOffset? EndsAt,
    string? CoverImageUrl,
    string? CardNumber,
    IReadOnlyList<RaffleRequest>? Raffles);

public sealed record RaffleRequest(
    Guid? Id,
    string PrizeName,
    string? PrizeDescription,
    decimal MinimumAmount,
    string? ImageUrl);

