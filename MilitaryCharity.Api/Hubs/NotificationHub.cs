using Microsoft.AspNetCore.SignalR;

namespace MilitaryCharity.Api.Hubs;

public class NotificationHub : Hub
{
    public Task JoinCampaignGroup(Guid campaignId)
        => Groups.AddToGroupAsync(Context.ConnectionId, CampaignGroup(campaignId));

    public Task LeaveCampaignGroup(Guid campaignId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, CampaignGroup(campaignId));

    public Task RegisterUser(Guid userId)
        => Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId));

    private static string CampaignGroup(Guid campaignId) => $"campaign-{campaignId}";
    private static string UserGroup(Guid userId) => $"user-{userId}";
}

