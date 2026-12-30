using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradingPlatform.Components;
using TradingPlatform.Data;
using TradingPlatform.Hubs;
using TradingPlatform.Models;
using TradingPlatform.Services;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<ApplicationDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => { o.LoginPath = "/login"; o.Cookie.SameSite = SameSiteMode.Lax; });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpClient<MarketDataService>(c => c.BaseAddress = new Uri("https://api.binance.com/"));
builder.Services.AddHttpClient<WebScrapingService>();
builder.Services.AddScoped<WalletService>();
builder.Services.AddScoped<TradingService>();
builder.Services.AddHostedService<BourseBackgroundService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

async Task SignIn(HttpContext ctx, ApplicationUser u)
{
    var id = new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
        new Claim(ClaimTypes.Name, u.Name)
    }, CookieAuthenticationDefaults.AuthenticationScheme);
    await ctx.SignInAsync(new ClaimsPrincipal(id));
}

app.MapPost("/auth/register", async (HttpContext ctx, ApplicationDbContext db,
    [FromForm] string name, [FromForm] string email, [FromForm] string password) =>
{
    if (string.IsNullOrWhiteSpace(name) || !email.Contains('@') || password.Length < 8
        || await db.Users.AnyAsync(u => u.Email == email))
        return Results.LocalRedirect("/register?error=1");
    var user = new ApplicationUser { Name = name, Email = email, Wallet = new Wallet() };
    user.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(user, password);
    db.Users.Add(user);
    await db.SaveChangesAsync();
    await SignIn(ctx, user);
    return Results.LocalRedirect("/wallet");
});

app.MapPost("/auth/login", async (HttpContext ctx, ApplicationDbContext db,
    [FromForm] string email, [FromForm] string password) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
    if (user is null || new PasswordHasher<ApplicationUser>()
            .VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
        return Results.LocalRedirect("/login?error=1");
    await SignIn(ctx, user);
    return Results.LocalRedirect("/wallet");
});

app.MapPost("/auth/logout", async (HttpContext ctx, IAntiforgery anti) =>
{
    await anti.ValidateRequestAsync(ctx);
    await ctx.SignOutAsync();
    return Results.LocalRedirect("/");
});

app.MapControllers();
app.MapHub<MarketHub>("/hubs/market");
app.MapHub<WalletHub>("/hubs/wallet");
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
