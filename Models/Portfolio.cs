namespace TradingPlatform.Models;
public class Portfolio
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public int AssetId { get; set; }
    public Asset? Asset { get; set; }
    public decimal Quantity { get; set; }
}
