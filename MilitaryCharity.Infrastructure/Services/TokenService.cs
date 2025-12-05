using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Domain.Entities;

namespace MilitaryCharity.Infrastructure.Services;

public sealed class TokenService : ITokenService
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration;

    public TokenService(IJwtTokenService jwtTokenService, IConfiguration configuration)
    {
        _jwtTokenService = jwtTokenService;
        _configuration = configuration;
    }

    public string GenerateAccessToken(User user)
    {
        return _jwtTokenService.GenerateToken(user);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public int GetRefreshTokenExpirationDays()
    {
        return int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
    }
}

