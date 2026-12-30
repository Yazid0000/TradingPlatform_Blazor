using Microsoft.EntityFrameworkCore;
using TradingPlatform.Models;

namespace TradingPlatform.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<MarketPrice> MarketPrices => Set<MarketPrice>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Portfolio> Portfolio => Set<Portfolio>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        foreach (var p in b.Model.GetEntityTypes().SelectMany(e => e.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal)))
        {
            p.SetPrecision(24);
            p.SetScale(8);
        }
        b.Entity<ApplicationUser>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Asset>().HasIndex(a => a.Symbol).IsUnique();
        b.Entity<Wallet>().HasIndex(w => w.UserId).IsUnique();
        b.Entity<Portfolio>().HasIndex(p => new { p.UserId, p.AssetId }).IsUnique();
        b.Entity<MarketPrice>().HasIndex(p => new { p.AssetId, p.CapturedAt });
        // Obligatoire avec EF Core quand une table porte un trigger
        b.Entity<Order>().ToTable("Orders", t => t.HasTrigger("trg_VerifierSolde"));
    }
}
