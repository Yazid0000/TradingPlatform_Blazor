using System.Net;
using System.Text.RegularExpressions;

namespace TradingPlatform.Services;

public class WebScrapingService(HttpClient http)
{
    // Seul ce domaine est autorisé (protection contre les requêtes SSRF)
    private const string AllowedHost = "www.casablanca-bourse.com";

    public async Task<string> GetTitleAsync(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" || uri.Host != AllowedHost)
            throw new ArgumentException("URL non autorisée.");
        var html = await http.GetStringAsync(uri);
        var m = Regex.Match(html, "<title[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        return m.Success ? WebUtility.HtmlDecode(m.Groups[1].Value.Trim()) : "(sans titre)";
    }
}
