namespace MilitaryCharity.Application.Campaigns.Dtos;

public sealed record RafflePrizeDto(
    string Name,
    string? Description,
    decimal MinimumAmount,
    string? ImageUrl);

