using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace InsureYouAI.Services;

public class GoogleCloudOptions
{
    public const string SectionName = "GoogleCloud";

    public string ApiKey { get; set; } = string.Empty;
    public double ToxicityThreshold { get; set; } = 0.6;
}

public record ModerationResult(bool IsToxic, double Score, string TranslatedText);

/// <summary>
/// Yorumu Google Translate ile İngilizceye çevirir ve Perspective API ile toksiklik skorunu ölçer.
/// API anahtarı tanımlı değilse moderasyon atlanır.
/// </summary>
public class CommentModerationService
{
    private readonly HttpClient _client;
    private readonly GoogleCloudOptions _options;
    private readonly ILogger<CommentModerationService> _logger;

    public CommentModerationService(HttpClient client, IOptions<GoogleCloudOptions> options, ILogger<CommentModerationService> logger)
    {
        _client = client;
        _options = options.Value;
        _logger = logger;
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.ApiKey);

    public async Task<ModerationResult?> AnalyzeAsync(string text)
    {
        if (!IsConfigured)
        {
            _logger.LogWarning("GoogleCloud:ApiKey tanımlı değil, yorum moderasyonu atlandı.");
            return null;
        }

        var english = await TranslateToEnglishAsync(text);

        var url = $"https://commentanalyzer.googleapis.com/v1alpha1/comments:analyze?key={_options.ApiKey}";
        var body = new
        {
            comment = new { text = english },
            languages = new[] { "en" },
            // Dictionary: JSON serileştiricinin "TOXICITY" anahtarını küçültmesini engeller
            requestedAttributes = new Dictionary<string, object> { ["TOXICITY"] = new { } }
        };

        var response = await _client.PostAsJsonAsync(url, body);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Perspective API hatası: {Error}", await response.Content.ReadAsStringAsync());
            return null;
        }

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        var score = result.GetProperty("attributeScores")
                          .GetProperty("TOXICITY")
                          .GetProperty("summaryScore")
                          .GetProperty("value").GetDouble();

        return new ModerationResult(score > _options.ToxicityThreshold, score, english);
    }

    private async Task<string> TranslateToEnglishAsync(string text)
    {
        var url = $"https://translation.googleapis.com/language/translate/v2?key={_options.ApiKey}";
        var response = await _client.PostAsJsonAsync(url, new { q = text, target = "en" });

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Translate API hatası: {Error}", await response.Content.ReadAsStringAsync());
            return text; // Çeviri olmazsa orijinal metinle devam et
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var translated = json.GetProperty("data").GetProperty("translations")[0].GetProperty("translatedText").GetString();
        return WebUtility.HtmlDecode(translated) ?? text;
    }
}
