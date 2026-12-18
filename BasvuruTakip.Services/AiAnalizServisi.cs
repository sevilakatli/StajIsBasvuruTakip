using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace BasvuruTakip.Services;

public interface IAiAnalizServisi
{
    Task<string> IlanUyumAnaliziAsync(string ozgecmisOzeti, string ilanMetni, CancellationToken ct = default);
}

public sealed class GeminiAiAnalizServisi : IAiAnalizServisi
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiAiAnalizServisi(HttpClient httpClient, string? apiKey = null)
    {
        _httpClient = httpClient;
        _apiKey = apiKey ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
    }

    public async Task<string> IlanUyumAnaliziAsync(string ozgecmisOzeti, string ilanMetni, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("GEMINI_API_KEY ortam değişkeni tanımlı değil.");

        string prompt =
            $"Aşağıdaki özgeçmiş özeti ile iş/staj ilanını karşılaştır. " +
            $"0-100 uyum puanı, eksik yetkinlikler ve 3 mülakat sorusu üret.\n\nÖZGEÇMİŞ:\n{ozgecmisOzeti}\n\nİLAN:\n{ilanMetni}";

        var payload = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
        using var body = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(endpoint, body, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(ct);
    }
}