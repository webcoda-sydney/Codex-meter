using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using CodexMeter.Models;

namespace CodexMeter.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public ApiClient(AuthService authService)
    {
        _authService = authService;
        _httpClient = new HttpClient();
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(HttpMethod method, string url)
    {
        var token = await _authService.GetAccessTokenAsync();
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    public async Task<UsageResponse> GetUsageAsync()
    {
        var request = await CreateRequestAsync(HttpMethod.Get, "https://chatgpt.com/backend-api/wham/usage");
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        var usage = await JsonSerializer.DeserializeAsync<UsageResponse>(stream);
        
        if (usage == null)
        {
            throw new InvalidOperationException("Failed to deserialize usage response.");
        }
        
        return usage;
    }

    public async Task<RateLimitResetResponse> GetRateLimitResetCreditsAsync()
    {
        var request = await CreateRequestAsync(HttpMethod.Get, "https://chatgpt.com/backend-api/wham/rate-limit-reset-credits");
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        var resetResponse = await JsonSerializer.DeserializeAsync<RateLimitResetResponse>(stream);
        
        if (resetResponse == null)
        {
            throw new InvalidOperationException("Failed to deserialize rate limit reset response.");
        }
        
        return resetResponse;
    }
}
