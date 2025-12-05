using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}

