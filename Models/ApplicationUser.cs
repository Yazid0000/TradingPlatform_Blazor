namespace TradingPlatform.Models;
public class ApplicationUser
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Wallet? Wallet { get; set; }
}
