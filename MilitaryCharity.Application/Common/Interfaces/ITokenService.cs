using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    int GetRefreshTokenExpirationDays();
}

