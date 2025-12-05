namespace MilitaryCharity.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? GetUserId();
    string? GetUserRole();
    bool IsAuthenticated();
    bool IsAdmin();
}

