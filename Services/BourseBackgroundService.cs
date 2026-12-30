using Microsoft.AspNetCore.SignalR;
using TradingPlatform.Hubs;

namespace TradingPlatform.Services;

public class BourseBackgroundService(IServiceScopeFactory scopes, IHubContext<MarketHub> hub,
    ILogger<BourseBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));
        do
        {
            try
            {
                using var scope = scopes.CreateScope();
                var market = scope.ServiceProvider.GetRequiredService<MarketDataService>();
                var quotes = await market.SyncAsync(ct);
                await hub.Clients.All.SendAsync("PricesUpdated", quotes, ct);
            }
            catch (Exception e) when (!ct.IsCancellationRequested)
            {
                logger.LogError(e, "Synchronisation Binance impossible");
            }
        } while (await timer.WaitForNextTickAsync(ct));
    }
}
