namespace TradingPlatform.Models;
public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public int AssetId { get; set; }
    public Asset? Asset { get; set; }
    public string Type { get; set; } = "buy";      // buy | sell
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = "pending"; // pending | executed | cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
