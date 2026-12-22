using System.Net.Http.Json;
using System.Text.Json;

namespace BasvuruTakip.Services;

public class AiAnalizServisi
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    private readonly string _model;

    public AiAnalizServisi(string model = "gemini-3.5-flash-lite")
    {
        _model = model;
    }

    public async Task<string> BasvuruAnalizEtAsync(
        string firmaAdi,
        string sektor,
        string sehir,
        string pozisyon,
        int? zorunluIsGunu = null,
        CancellationToken cancellationToken = default)
    {
        var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY", EnvironmentVariableTarget.User)
                     ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
            return YerelAnalizUret(firmaAdi, sektor, sehir, pozisyon, zorunluIsGunu,
                "GEMINI_API_KEY bulunamadı; yerel özet üretildi.");

        var gunBilgisi = zorunluIsGunu.HasValue ? $"{zorunluIsGunu} iş günü" : "Belirtilmemiş";
        var prompt = $"""
            Sen bir kariyer ve staj danışmanısın. Şu başvuruyu kısa, net ve Türkçe analiz et:
            - Firma: {firmaAdi}
            - Sektör: {sektor}
            - Şehir: {sehir}
            - Pozisyon: {pozisyon}
            - Zorunlu İş Günü: {gunBilgisi}

            1) Beklentiler (2-3 madde)
            2) Hazırlık konuları
            3) 1-2 pratik ipucu
            """;

        try
        {
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Add("x-goog-api-key", apiKey);
            request.Content = JsonContent.Create(new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            });

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var rawJson = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                return YerelAnalizUret(firmaAdi, sektor, sehir, pozisyon, zorunluIsGunu,
                    $"Gemini API {(int)response.StatusCode} döndü; yerel özet üretildi.");

            return MetniAyikla(rawJson);
        }
        catch (Exception ex)
        {
            return YerelAnalizUret(firmaAdi, sektor, sehir, pozisyon, zorunluIsGunu,
                $"Bağlantı/servis hatası ({ex.Message}); yerel özet üretildi.");
        }
    }

    private static string MetniAyikla(string rawJson)
    {
        using var doc = JsonDocument.Parse(rawJson);
        var root = doc.RootElement;

        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            return "Modelden yanıt alınamadı.";

        var parts = candidates[0].GetProperty("content").GetProperty("parts");
        var metinler = new List<string>();
        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("text", out var textProp))
                metinler.Add(textProp.GetString() ?? string.Empty);
        }

        var sonuc = string.Join(Environment.NewLine, metinler)
            .Replace("**", string.Empty)
            .Replace("###", string.Empty)
            .Replace("* ", "• ")
            .Replace("*", string.Empty)
            .Trim();

        return string.IsNullOrWhiteSpace(sonuc) ? "Boş yanıt döndü." : sonuc;
    }

    private static string YerelAnalizUret(
        string firmaAdi,
        string sektor,
        string sehir,
        string pozisyon,
        int? zorunluIsGunu,
        string not)
    {
        var sureMetni = zorunluIsGunu.HasValue ? $"{zorunluIsGunu} iş günü" : "standart dönem";
        return $"""
            [{not}]

            Başvuru: {firmaAdi} ({sektor} / {sehir}) — {pozisyon} ({sureMetni})
            1) Beklentiler: Temel kod okuma, görev takibi, ekip içi iletişim ve dokümantasyon.
            2) Hazırlık: OOP prensipleri, Git iş akışı, EF Core/SQLite yapısı ve proje akışı.
            3) İpucu: Başvuru notlarına somut bir repo/ekran görüntüsü ekle ve kararlarını gerekçelendir.
            """;
    }
}