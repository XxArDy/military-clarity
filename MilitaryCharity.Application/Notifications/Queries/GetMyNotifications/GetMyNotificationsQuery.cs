using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Application.Common.Mappings;

namespace MilitaryCharity.Application.Notifications.Queries.GetMyNotifications;

public record GetMyNotificationsQuery(int Page, int PageSize) : IRequest<PaginatedList<NotificationDto>>;

public record GetUnreadNotificationsQuery(int Count = 10) : IRequest<List<NotificationDto>>;

public class GetMyNotificationsQueryHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<GetMyNotificationsQuery, PaginatedList<NotificationDto>>
{
    public async Task<PaginatedList<NotificationDto>> Handle(GetMyNotificationsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId() ?? throw new UnauthorizedAccessException();

        return await dbContext.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto(
                n.Id,
                n.Title,
                n.Message,
                n.Type,
                n.IsRead,
                n.CreatedAt,
                n.CampaignId))
            .PaginatedListAsync(request.Page, request.PageSize);
    }
}

public class GetUnreadNotificationsQueryHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<GetUnreadNotificationsQuery, List<NotificationDto>>
{
    public async Task<List<NotificationDto>> Handle(GetUnreadNotificationsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId() ?? throw new UnauthorizedAccessException();

        return await dbContext.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .Take(request.Count)
            .Select(n => new NotificationDto(
                n.Id,
                n.Title,
                n.Message,
                n.Type,
                n.IsRead,
                n.CreatedAt,
                n.CampaignId))
            .ToListAsync(cancellationToken);
    }
}
