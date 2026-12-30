using Microsoft.AspNetCore.SignalR;
namespace TradingPlatform.Hubs;

// Diffusion des prix : le serveur envoie "PricesUpdated" à tous les clients
public class MarketHub : Hub { }
