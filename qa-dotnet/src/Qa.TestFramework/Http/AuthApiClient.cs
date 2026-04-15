using System.Net.Http.Json;
using System.Text.Json;
using Qa.TestFramework.Constants;
using Qa.TestFramework.Helpers;
using Qa.TestFramework.Models;

namespace Qa.TestFramework.Http;

public sealed class AuthApiClient
{
    private readonly HttpClient _http;
    private readonly IBearerTokenStore _tokens;

    public AuthApiClient(HttpClient http, IBearerTokenStore tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    /// <summary>POST /api/auth/login. Optionally stores JWT for subsequent authenticated calls.</summary>
    public async Task<(HttpStatusCode Status, ApiResponseDto<AuthResponseDto>? Body)> LoginAsync(
        LoginRequestDto request,
        bool captureTokenOnSuccess = true,
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.PostAsJsonAsync(ApiRoutes.AuthLogin, request, JsonDefaults.Options, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var body = JsonSerializer.Deserialize<ApiResponseDto<AuthResponseDto>>(json, JsonDefaults.Options);

        if (captureTokenOnSuccess && response.IsSuccessStatusCode && body?.Success == true && body.Data is not null)
            _tokens.Token = body.Data.Token;

        return (response.StatusCode, body);
    }

    public void Logout() => _tokens.Clear();
}
