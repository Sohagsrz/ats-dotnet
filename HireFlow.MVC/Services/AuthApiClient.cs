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

    public AuthResponseDTO Login(LoginRequestDTO request)
    {
        var response = _http.PostAsJsonAsync("api/auth/login", request).GetAwaiter().GetResult();
        if (!response.IsSuccessStatusCode)
        {
            return new AuthResponseDTO
            {
                Success = false,
                Error = ReadError(response) ?? "Invalid email or password."
            };
        }

        return response.Content.ReadFromJsonAsync<AuthResponseDTO>(JsonOptions).GetAwaiter().GetResult()
            ?? new AuthResponseDTO { Success = false, Error = "Empty response from auth server." };
    }

    public AuthResponseDTO Register(RegisterRequestDTO request)
    {
        var response = _http.PostAsJsonAsync("api/auth/register", request).GetAwaiter().GetResult();
        if (!response.IsSuccessStatusCode)
        {
            return new AuthResponseDTO
            {
                Success = false,
                Error = ReadError(response) ?? "Registration failed."
            };
        }

        return response.Content.ReadFromJsonAsync<AuthResponseDTO>(JsonOptions).GetAwaiter().GetResult()
            ?? new AuthResponseDTO { Success = false, Error = "Empty response from auth server." };
    }

    private static string? ReadError(HttpResponseMessage response)
    {
        try
        {
            var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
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
