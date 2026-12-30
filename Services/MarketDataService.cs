using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TradingPlatform.Data;
using TradingPlatform.Models;

namespace TradingPlatform.Services;

public record Quote(int AssetId, string Symbol, string Name, decimal Price, decimal VariationPercent);
public record Candle(long Time, decimal Open, decimal High, decimal Low, decimal Close, decimal Volume);

public class MarketDataService(HttpClient http, IDbContextFactory<ApplicationDbContext> factory)
{
    public static readonly Dictionary<string, string> Cryptos = new()
    {
        ["BTCUSDT"] = "Bitcoin", ["ETHUSDT"] = "Ethereum", ["BNBUSDT"] = "BNB", ["SOLUSDT"] = "Solana"
    };
    public static readonly string[] Intervals = ["1m", "5m", "15m", "1h", "4h", "1d"];

    private static decimal D(JsonElement e) => decimal.Parse(e.GetString()!, CultureInfo.InvariantCulture);

    public async Task<List<Quote>> SyncAsync(CancellationToken ct = default)
    {
        var quotes = new List<Quote>();
        await using var db = await factory.CreateDbContextAsync(ct);
        foreach (var (symbol, name) in Cryptos)
        {
            var t = await http.GetFromJsonAsync<JsonElement>($"api/v3/ticker/24hr?symbol={symbol}", ct);
            var asset = await db.Assets.FirstOrDefaultAsync(a => a.Symbol == symbol, ct);
            if (asset is null)
            {
                asset = new Asset { Symbol = symbol, Name = name, Sector = "Cryptocurrency" };
                db.Assets.Add(asset);
                await db.SaveChangesAsync(ct);
            }
            var price = new MarketPrice
            {
                AssetId = asset.Id,
                Price = D(t.GetProperty("lastPrice")),
                Variation = D(t.GetProperty("priceChange")),
                VariationPercent = D(t.GetProperty("priceChangePercent")),
                Volume = D(t.GetProperty("volume"))
            };
            db.MarketPrices.Add(price);
            quotes.Add(new Quote(asset.Id, symbol, name, price.Price, price.VariationPercent));
        }
        await db.SaveChangesAsync(ct);
        return quotes;
    }

    public async Task<List<Quote>> LatestAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var assets = await db.Assets.Where(a => a.IsActive).ToListAsync();
        var list = new List<Quote>();
        foreach (var a in assets)
        {
            var p = await db.MarketPrices.Where(x => x.AssetId == a.Id)
                .OrderByDescending(x => x.CapturedAt).FirstOrDefaultAsync();
            list.Add(new Quote(a.Id, a.Symbol, a.Name, p?.Price ?? 0, p?.VariationPercent ?? 0));
        }
        return list;
    }

    public async Task<List<Candle>> KlinesAsync(string symbol, string interval, int limit = 200)
    {
        if (!Cryptos.ContainsKey(symbol) || !Intervals.Contains(interval))
            throw new ArgumentException("Symbole ou intervalle invalide.");
        var data = await http.GetFromJsonAsync<JsonElement>(
            $"api/v3/klines?symbol={symbol}&interval={interval}&limit={Math.Clamp(limit, 1, 1000)}");
        return data.EnumerateArray().Select(c => new Candle(
            c[0].GetInt64() / 1000, D(c[1]), D(c[2]), D(c[3]), D(c[4]), D(c[5]))).ToList();
    }
}
