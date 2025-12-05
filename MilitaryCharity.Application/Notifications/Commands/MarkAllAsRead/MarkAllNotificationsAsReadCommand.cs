using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Notifications.Commands.MarkAllAsRead;

public record MarkAllNotificationsAsReadCommand : IRequest<Result>;

public record MarkShownNotificationsAsReadCommand(List<Guid> NotificationIds) : IRequest<Result>;

public class MarkAllNotificationsAsReadCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<MarkAllNotificationsAsReadCommand, Result>
{
    public async Task<Result> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId() ?? throw new UnauthorizedAccessException();

        var notifications = await dbContext.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var notification in notifications)
        {
            notification.MarkAsRead();
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

public class MarkShownNotificationsAsReadCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<MarkShownNotificationsAsReadCommand, Result>
{
    public async Task<Result> Handle(MarkShownNotificationsAsReadCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId() ?? throw new UnauthorizedAccessException();

        var notifications = await dbContext.Notifications
            .Where(n => n.UserId == userId && request.NotificationIds.Contains(n.Id) && !n.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var notification in notifications)
        {
            notification.MarkAsRead();
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
