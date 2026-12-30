using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradingPlatform.Services;
namespace TradingPlatform.Controllers;

public record OrderRequest(int AssetId, string Type, decimal Quantity, decimal Price);

[Authorize, ApiController, Route("api/trading")]
public class TradingController(TradingService trading) : ControllerBase
{
    [HttpPost("orders")]
    public async Task<IActionResult> Store(OrderRequest r)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        try
        {
            var o = await trading.CreateOrderAsync(userId, r.AssetId, r.Type, r.Quantity, r.Price);
            return Ok(new { o.Id, o.Status });
        }
        catch (ArgumentException e) { return BadRequest(e.Message); }
        catch (DbUpdateException) { return BadRequest("Ordre refusé (solde insuffisant ?)."); }
    }
}
