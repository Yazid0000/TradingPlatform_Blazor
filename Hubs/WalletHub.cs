using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
namespace TradingPlatform.Hubs;

// Chaque utilisateur connecté reçoit uniquement les mises à jour de son portefeuille
[Authorize]
public class WalletHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var id = Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await Groups.AddToGroupAsync(Context.ConnectionId, id);
        await base.OnConnectedAsync();
    }
}
