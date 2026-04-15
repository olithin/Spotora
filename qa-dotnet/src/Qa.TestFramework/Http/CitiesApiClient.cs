using System.Text.Json;
using Qa.TestFramework.Constants;
using Qa.TestFramework.Helpers;
using Qa.TestFramework.Models;

namespace Qa.TestFramework.Http;

public sealed class CitiesApiClient
{
    private readonly HttpClient _http;

    public CitiesApiClient(HttpClient http) => _http = http;

    public async Task<(HttpStatusCode Status, ApiResponseDto<List<CityListItemDto>>? Body)> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync(ApiRoutes.Cities, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var body = JsonSerializer.Deserialize<ApiResponseDto<List<CityListItemDto>>>(json, JsonDefaults.Options);
        return (response.StatusCode, body);
    }

    public async Task<(HttpStatusCode Status, ApiResponseDto<CityDetailDto>? Body)> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync($"{ApiRoutes.Cities}/{Uri.EscapeDataString(slug)}", cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var body = JsonSerializer.Deserialize<ApiResponseDto<CityDetailDto>>(json, JsonDefaults.Options);
        return (response.StatusCode, body);
    }
}
