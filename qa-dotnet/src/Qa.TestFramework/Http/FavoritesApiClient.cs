using System.Net.Http.Json;
using System.Text.Json;
using Qa.TestFramework.Constants;
using Qa.TestFramework.Helpers;
using Qa.TestFramework.Models;

namespace Qa.TestFramework.Http;

public sealed class FavoritesApiClient
{
    private readonly HttpClient _http;

    public FavoritesApiClient(HttpClient http) => _http = http;

    public async Task<(HttpStatusCode Status, ApiResponseDto<List<FavoriteDto>>? Body)> GetMineAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync(ApiRoutes.MyFavorites, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var body = JsonSerializer.Deserialize<ApiResponseDto<List<FavoriteDto>>>(json, JsonDefaults.Options);
        return (response.StatusCode, body);
    }

    public async Task<(HttpStatusCode Status, ApiResponseDto<FavoriteDto>? Body)> AddAsync(
        CreateFavoriteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.PostAsJsonAsync(ApiRoutes.Favorites, request, JsonDefaults.Options, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var body = JsonSerializer.Deserialize<ApiResponseDto<FavoriteDto>>(json, JsonDefaults.Options);
        return (response.StatusCode, body);
    }
}
