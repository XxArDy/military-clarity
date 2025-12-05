using MediatR;
using Microsoft.EntityFrameworkCore;
using MilitaryCharity.Application.Common.Interfaces;
using MilitaryCharity.Application.Common.Models;

namespace MilitaryCharity.Application.Notifications.Commands.MarkAsRead;

public record MarkNotificationAsReadCommand(Guid Id) : IRequest<Result>;

public class MarkNotificationAsReadCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentUserService currentUserService) : IRequestHandler<MarkNotificationAsReadCommand, Result>
{
    public async Task<Result> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetUserId() ?? throw new UnauthorizedAccessException();

        var notification = await dbContext.Notifications
            .FirstOrDefaultAsync(n => n.Id == request.Id && n.UserId == userId, cancellationToken);

        if (notification == null)
        {
            return Result.Failure("Notification not found");
        }

        notification.MarkAsRead();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
