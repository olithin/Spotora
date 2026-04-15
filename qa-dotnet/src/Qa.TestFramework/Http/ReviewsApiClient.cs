using System.Net.Http.Json;
using System.Text.Json;
using Qa.TestFramework.Constants;
using Qa.TestFramework.Helpers;
using Qa.TestFramework.Models;

namespace Qa.TestFramework.Http;

public sealed class ReviewsApiClient
{
    private readonly HttpClient _http;

    public ReviewsApiClient(HttpClient http) => _http = http;

    public async Task<(HttpStatusCode Status, ApiResponseDto<ReviewDto>? Body)> CreateAsync(
        CreateReviewRequestDto request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _http.PostAsJsonAsync(ApiRoutes.Reviews, request, JsonDefaults.Options, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var body = JsonSerializer.Deserialize<ApiResponseDto<ReviewDto>>(json, JsonDefaults.Options);
        return (response.StatusCode, body);
    }
}
