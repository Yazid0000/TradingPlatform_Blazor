using System.Data;
using Microsoft.EntityFrameworkCore;
using TradingPlatform.Data;
using TradingPlatform.Models;

namespace TradingPlatform.Services;

public class WalletService(IDbContextFactory<ApplicationDbContext> factory)
{
    public async Task<Wallet> GetAsync(int userId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var wallet = await db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
        if (wallet is null)
        {
            wallet = new Wallet { UserId = userId };
            db.Wallets.Add(wallet);
            await db.SaveChangesAsync();
        }
        return wallet;
    }

    // amount > 0 : dépôt ; amount < 0 : retrait
    public async Task<string> MoveAsync(int userId, decimal amount)
    {
        if (amount == 0 || Math.Abs(amount) > 1_000_000) return "Montant invalide.";
        await using var db = await factory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var wallet = await db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
        if (wallet is null) return "Portefeuille introuvable.";
        if (wallet.Balance + amount < 0) return "Solde insuffisant.";
        wallet.Balance += amount;
        db.WalletTransactions.Add(new WalletTransaction
        {
            WalletId = wallet.Id,
            Type = amount > 0 ? "deposit" : "withdraw",
            Amount = Math.Abs(amount)
        });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return "Opération réussie.";
    }

    public async Task<List<WalletTransaction>> HistoryAsync(int userId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.WalletTransactions.Where(t => t.Wallet!.UserId == userId)
            .OrderByDescending(t => t.CreatedAt).Take(100).ToListAsync();
    }
}
