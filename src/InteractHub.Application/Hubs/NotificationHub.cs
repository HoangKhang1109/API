using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace InteractHub.Application.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
    }
}
