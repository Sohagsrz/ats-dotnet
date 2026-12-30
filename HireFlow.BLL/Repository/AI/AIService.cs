using HireFlow.Common.Configuration;
using HireFlow.Common.DTOs.Admin;
using System.Net.Http.Json;
using System.Text.Json;

namespace HireFlow.BLL.Repository.AI;

public class AIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly GeminiSettings _settings;

    public AIService(HttpClient httpClient, GeminiSettings settings)
    {
        _httpClient = httpClient;
        _settings = settings;
    }

    public AIResponseDTO GenerateText(AIRequestDTO request)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            return new AIResponseDTO
            {
                Success = false,
                Provider = "Gemini",
                Error = "Gemini:ApiKey is not configured."
            };
        }

        var model = string.IsNullOrWhiteSpace(_settings.Model) ? "gemini-2.5-flash-lite" : _settings.Model;
        var baseUrl = string.IsNullOrWhiteSpace(_settings.BaseUrl)
            ? "https://generativelanguage.googleapis.com/v1beta/models"
            : _settings.BaseUrl.TrimEnd('/');

        var endpoint = $"{baseUrl}/{model}:generateContent?key={_settings.ApiKey}";

        var promptText = string.IsNullOrWhiteSpace(request.SystemInstruction)
            ? request.Prompt
            : $"{request.SystemInstruction}\n\n{request.Prompt}";

        var payload = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = promptText } }
                }
            }
        };

        try
        {
            using var response = _httpClient.PostAsJsonAsync(endpoint, payload).GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode)
            {
                return new AIResponseDTO
                {
                    Success = false,
                    Provider = "Gemini",
                    Error = $"AI provider returned HTTP {(int)response.StatusCode}."
                };
            }

            using var stream = response.Content.ReadAsStream();
            using var doc = JsonDocument.Parse(stream);

            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return new AIResponseDTO
            {
                Success = true,
                Provider = "Gemini",
                Content = text ?? string.Empty
            };
        }
        catch (Exception ex)
        {
            return new AIResponseDTO
            {
                Success = false,
                Provider = "Gemini",
                Error = ex.Message
            };
        }
    }
}
