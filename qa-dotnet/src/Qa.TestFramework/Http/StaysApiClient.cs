using System.Text.Json;
using Qa.TestFramework.Constants;
using Qa.TestFramework.Helpers;
using Qa.TestFramework.Models;

namespace Qa.TestFramework.Http;

public sealed class StaysApiClient
{
    private readonly HttpClient _http;

    public StaysApiClient(HttpClient http) => _http = http;

    public async Task<(HttpStatusCode Status, ApiResponseDto<PagedResultDto<StayListItemDto>>? Body)> GetByCitySlugAsync(
        string citySlug,
        CancellationToken cancellationToken = default)
    {
        var url = $"{ApiRoutes.Stays}?citySlug={Uri.EscapeDataString(citySlug)}";
        using var response = await _http.GetAsync(url, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var body = JsonSerializer.Deserialize<ApiResponseDto<PagedResultDto<StayListItemDto>>>(json, JsonDefaults.Options);
        return (response.StatusCode, body);
    }
}
