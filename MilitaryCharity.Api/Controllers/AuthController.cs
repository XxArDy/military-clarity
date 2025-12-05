using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MilitaryCharity.Application.Auth.Commands.Login;
using MilitaryCharity.Application.Auth.Commands.Logout;
using MilitaryCharity.Application.Auth.Commands.RefreshToken;
using MilitaryCharity.Application.Auth.Commands.Register;
using MilitaryCharity.Application.Auth.Queries.GetCurrentUser;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    ISender sender,
    ICurrentUserService currentUserService,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(request.Email, request.Password, request.DisplayName, request.Role);
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            return BadRequest(new { error = result.Error ?? "Помилка реєстрації." });
        }

        var registerResponse = result.Value;
        SetAuthCookies(registerResponse.AccessToken, registerResponse.RefreshToken);

        return Ok(new
        {
            user = new
            {
                registerResponse.UserId,
                registerResponse.Email,
                registerResponse.DisplayName,
                registerResponse.Role
            },
            accessToken = registerResponse.AccessToken
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            return Unauthorized(new { error = result.Error ?? "Помилка входу." });
        }

        var loginResponse = result.Value;
        SetAuthCookies(loginResponse.AccessToken, loginResponse.RefreshToken);

        return Ok(new
        {
            user = new
            {
                loginResponse.UserId,
                loginResponse.Email,
                loginResponse.DisplayName,
                loginResponse.Role
            },
            accessToken = loginResponse.AccessToken
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId() ?? Guid.Empty;
        var refreshToken = Request.Cookies["refreshToken"];

        var command = new LogoutCommand(userId, refreshToken);
        await sender.Send(command, cancellationToken);

        ClearAuthCookies();
        return Ok();
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new { error = "Refresh token не знайдено." });
        }

        var command = new RefreshTokenCommand(refreshToken);
        var result = await sender.Send(command, cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            return Unauthorized(new { error = result.Error ?? "Помилка оновлення токену." });
        }

        var refreshResponse = result.Value;
        SetAuthCookies(refreshResponse.AccessToken, refreshResponse.RefreshToken);

        return Ok(new
        {
            user = new
            {
                refreshResponse.UserId,
                refreshResponse.Email,
                refreshResponse.DisplayName,
                refreshResponse.Role
            },
            accessToken = refreshResponse.AccessToken
        });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var query = new GetCurrentUserQuery(userId.Value);
        var result = await sender.Send(query, cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            return NotFound(new { error = result.Error ?? "Користувач не знайдено." });
        }

        var currentUser = result.Value;
        return Ok(new
        {
            currentUser.Id,
            currentUser.Email,
            currentUser.DisplayName,
            currentUser.PhoneNumber,
            currentUser.Role
        });
    }

    private void SetAuthCookies(string accessToken, string refreshToken)
    {
        var accessTokenExpirationMinutes = configuration.GetValue<int>("Auth:AccessTokenExpirationMinutes", 15);
        var refreshTokenExpirationDays = configuration.GetValue<int>("Auth:RefreshTokenExpirationDays", 7);
        
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddMinutes(accessTokenExpirationMinutes),
            Path = "/",
            Domain = null
        };

        Response.Cookies.Append("accessToken", accessToken, cookieOptions);

        var refreshCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(refreshTokenExpirationDays),
            Path = "/",
            Domain = null
        };

        Response.Cookies.Append("refreshToken", refreshToken, refreshCookieOptions);
    }

    private void ClearAuthCookies()
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Domain = null
        };

        Response.Cookies.Delete("accessToken", cookieOptions);
        Response.Cookies.Delete("refreshToken", cookieOptions);
    }
}

public sealed record RegisterRequest(
    string Email,
    string Password,
    string? DisplayName,
    string? Role);

public sealed record LoginRequest(
    string Email,
    string Password);
