namespace TradingPlatform.Models;
public class WalletTransaction
{
    public int Id { get; set; }
    public int WalletId { get; set; }
    public Wallet? Wallet { get; set; }
    public string Type { get; set; } = "deposit"; // deposit | withdraw
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
