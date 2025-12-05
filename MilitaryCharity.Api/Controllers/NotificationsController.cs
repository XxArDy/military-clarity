using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilitaryCharity.Application.Notifications.Commands.MarkAllAsRead;
using MilitaryCharity.Application.Notifications.Commands.MarkAsRead;
using MilitaryCharity.Application.Notifications.Queries.GetMyNotifications;

namespace MilitaryCharity.Api.Controllers;

[Authorize]
[Route("api/notifications")]
[ApiController]
public class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await sender.Send(new GetMyNotificationsQuery(page, pageSize));
        return Ok(result);
    }

    [HttpGet("unread")]
    public async Task<IActionResult> GetUnreadNotifications([FromQuery] int count = 10)
    {
        var result = await sender.Send(new GetUnreadNotificationsQuery(count));
        return Ok(result);
    }

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        await sender.Send(new MarkNotificationAsReadCommand(id));
        return NoContent();
    }

    [HttpPost("read-shown")]
    public async Task<IActionResult> MarkShownAsRead([FromBody] MarkShownNotificationsAsReadRequest request)
    {
        await sender.Send(new MarkShownNotificationsAsReadCommand(request.NotificationIds));
        return NoContent();
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await sender.Send(new MarkAllNotificationsAsReadCommand());
        return NoContent();
    }
}

public record MarkShownNotificationsAsReadRequest(List<Guid> NotificationIds);
