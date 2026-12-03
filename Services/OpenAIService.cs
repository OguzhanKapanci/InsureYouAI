using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace InsureYouAI.Services;

public class OpenAIOptions
{
    public const string SectionName = "OpenAI";

    public string ApiKey { get; set; } = string.Empty;
    public string ChatModel { get; set; } = "gpt-4o";
    public string ImageModel { get; set; } = "dall-e-2";
}

/// <summary>
/// OpenAI isteklerini tek bir yerden yönetir. API anahtarı koddan değil,
/// yapılandırmadan (user-secrets / ortam değişkeni) okunur.
/// </summary>
public class OpenAIService
{
    private readonly HttpClient _client;
    private readonly OpenAIOptions _options;

    public OpenAIService(HttpClient client, IOptions<OpenAIOptions> options)
    {
        _client = client;
        _options = options.Value;
        _client.BaseAddress = new Uri("https://api.openai.com/");
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.ApiKey);

    public async Task<string> ChatAsync(string systemPrompt, string userPrompt, double temperature = 0.7, int? maxTokens = null)
    {
        var body = new Dictionary<string, object>
        {
            ["model"] = _options.ChatModel,
            ["messages"] = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            ["temperature"] = temperature
        };
        if (maxTokens.HasValue)
        {
            body["max_tokens"] = maxTokens.Value;
        }

        using var doc = await PostAsync("v1/chat/completions", body);
        return doc.RootElement
                  .GetProperty("choices")[0]
                  .GetProperty("message")
                  .GetProperty("content")
                  .GetString() ?? string.Empty;
    }

    public async Task<string> CreateImageAsync(string prompt, string size = "512x512")
    {
        var body = new
        {
            model = _options.ImageModel,
            prompt,
            n = 1,
            size
        };

        using var doc = await PostAsync("v1/images/generations", body);
        return doc.RootElement.GetProperty("data")[0].GetProperty("url").GetString() ?? string.Empty;
    }

    private async Task<JsonDocument> PostAsync(string path, object body)
    {
        if (!IsConfigured)
        {
            throw new OpenAIException("OpenAI API anahtarı tanımlı değil. README'deki kurulum adımlarına bakın.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(body)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

        using var response = await _client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new OpenAIException($"OpenAI hatası ({(int)response.StatusCode}): {text}");
        }

        try
        {
            return JsonDocument.Parse(text);
        }
        catch (JsonException)
        {
            throw new OpenAIException("OpenAI yanıtı beklenen formatta değil.");
        }
    }
}

public class OpenAIException : Exception
{
    public OpenAIException(string message) : base(message) { }
}
