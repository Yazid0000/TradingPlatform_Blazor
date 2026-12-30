namespace TradingPlatform.Models;
public class Wallet
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "MAD";
}
