using Microsoft.EntityFrameworkCore;
using TradingPlatform.Data;
using TradingPlatform.Models;

namespace TradingPlatform.Services;

public class TradingService(IDbContextFactory<ApplicationDbContext> factory)
{
    public async Task<Order> CreateOrderAsync(int userId, int assetId, string type, decimal quantity, decimal price)
    {
        if (type is not ("buy" or "sell")) throw new ArgumentException("Type d'ordre invalide.");
        if (quantity <= 0 || price <= 0 || quantity > 1_000_000 || price > 10_000_000)
            throw new ArgumentException("Quantité et prix doivent être positifs et raisonnables.");

        await using var db = await factory.CreateDbContextAsync();
        if (!await db.Assets.AnyAsync(a => a.Id == assetId && a.IsActive))
            throw new ArgumentException("Actif inconnu.");

        var order = new Order { UserId = userId, AssetId = assetId, Type = type, Quantity = quantity, Price = price };
        db.Orders.Add(order);
        await db.SaveChangesAsync(); // le trigger SQL refuse un achat si le solde est insuffisant
        return order;
    }

    public async Task<List<Order>> OrdersAsync(int userId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Orders.Include(o => o.Asset).Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt).Take(10).ToListAsync();
    }
}
