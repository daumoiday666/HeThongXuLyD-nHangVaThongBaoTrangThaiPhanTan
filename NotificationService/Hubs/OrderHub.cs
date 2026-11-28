using Microsoft.AspNetCore.SignalR;

namespace NotificationService.Hubs;

public class OrderHub : Hub
{
    public Task SendOrderStatus(string orderId, string status)
    {
        return Clients.All.SendAsync("ReceiveOrderStatus", orderId, status);
    }
}