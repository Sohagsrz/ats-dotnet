using HireFlow.Common.DTOs.Auth;
using System.Net.Http.Json;
using System.Text.Json;

namespace HireFlow.MVC.Services;

public class AuthApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AuthApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<(bool Success, AuthResponseDTO? Data, string? Error)> LoginAsync(LoginRequestDTO request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request);
        if (!response.IsSuccessStatusCode)
        {
            var err = await ReadErrorAsync(response);
            return (false, null, err ?? "Invalid email or password.");
        }

        var data = await response.Content.ReadFromJsonAsync<AuthResponseDTO>(JsonOptions);
        return (data != null, data, data == null ? "Empty response from auth server." : null);
    }

    public async Task<(bool Success, AuthResponseDTO? Data, string? Error)> RegisterAsync(RegisterRequestDTO request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request);
        if (!response.IsSuccessStatusCode)
        {
            var err = await ReadErrorAsync(response);
            return (false, null, err ?? "Registration failed.");
        }

        var data = await response.Content.ReadFromJsonAsync<AuthResponseDTO>(JsonOptions);
        return (data != null, data, data == null ? "Empty response from auth server." : null);
    }

    private static async Task<string?> ReadErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("message", out var msg))
            {
                return msg.GetString();
            }
        }
        catch
        {
        }

        return null;
    }
}
