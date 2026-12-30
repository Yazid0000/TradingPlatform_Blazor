using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TradingPlatform.Hubs;
using TradingPlatform.Services;
namespace TradingPlatform.Controllers;

[Authorize, ApiController, Route("api/wallet")]
public class WalletController(WalletService wallets, IHubContext<WalletHub> hub) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Show()
    {
        var w = await wallets.GetAsync(UserId);
        return Ok(new { w.Balance, w.Currency });
    }

    [HttpPost("move")]
    public async Task<IActionResult> Move([FromBody] decimal amount)
    {
        var message = await wallets.MoveAsync(UserId, amount);
        var w = await wallets.GetAsync(UserId);
        await hub.Clients.Group(UserId.ToString()).SendAsync("BalanceUpdated", w.Balance);
        return Ok(new { message, w.Balance });
    }
}
