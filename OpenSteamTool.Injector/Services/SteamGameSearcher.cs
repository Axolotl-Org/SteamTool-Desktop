using System.Net.Http;
using System.Text.Json;

namespace OpenSteamTool.Injector.Services;

/// <summary>
/// Steam 游戏搜索结果
/// </summary>
public record SteamGameSearchResult(
    int AppId,
    string Name,
    string? CapsuleImage,
    string? Developer,
    string? PriceText,
    bool IsFree
);

/// <summary>
/// Steam Store 搜索服务
/// </summary>
public static class SteamGameSearcher
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    /// <summary>
    /// 通过 Steam Store Search API 搜索游戏
    /// </summary>
    public static async Task<List<SteamGameSearchResult>> SearchAsync(string keyword, int maxResults = 25)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return [];

        var url = $"https://store.steampowered.com/api/storesearch/?term={Uri.EscapeDataString(keyword)}&l=schinese&cc=CN&v=1";

        try
        {
            var response = await HttpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return ParseSearchResponse(json, maxResults);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"网络请求失败: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"搜索失败: {ex.Message}", ex);
        }
    }

    private static List<SteamGameSearchResult> ParseSearchResponse(string json, int maxResults)
    {
        var results = new List<SteamGameSearchResult>();

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (!root.TryGetProperty("items", out var items))
            return results;

        int count = 0;
        foreach (var item in items.EnumerateArray())
        {
            if (count >= maxResults) break;

            try
            {
                var appId = item.TryGetProperty("id", out var idEl) ? idEl.GetInt32() : 0;
                var name = item.TryGetProperty("name", out var nameEl) ? nameEl.GetString() ?? "(未知)" : "(未知)";
                var capsule = item.TryGetProperty("capsule", out var capEl) ? capEl.GetString() : null;

                string? developer = null;
                if (item.TryGetProperty("developer", out var devEl))
                    developer = devEl.GetString();

                string? priceText = null;
                bool isFree = false;
                if (item.TryGetProperty("price", out var priceEl))
                {
                    if (priceEl.TryGetProperty("final_formatted", out var priceFormatted))
                        priceText = priceFormatted.GetString();
                    if (priceEl.TryGetProperty("is_free", out var freeEl))
                        isFree = freeEl.GetBoolean();
                }

                if (appId > 0)
                {
                    results.Add(new SteamGameSearchResult(
                        appId, name, capsule, developer,
                        priceText ?? (isFree ? "免费" : null),
                        isFree));
                    count++;
                }
            }
            catch
            {
                // 跳过解析失败的条目
            }
        }

        return results;
    }
}
