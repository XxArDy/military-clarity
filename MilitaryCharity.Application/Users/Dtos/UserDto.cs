namespace MilitaryCharity.Application.Users.Dtos;

public sealed record UserDto(
    Guid Id,
    string Email,
    string? DisplayName,
    string Role,
    bool IsVerified,
    DateTimeOffset CreatedAt);

