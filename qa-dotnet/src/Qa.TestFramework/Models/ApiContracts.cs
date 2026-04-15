using System.Text.Json.Serialization;

namespace Qa.TestFramework.Models;

public sealed class ApiResponseDto<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
}

public sealed class ApiResponseDto
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }
}

public sealed class LoginRequestDto
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public sealed class AuthResponseDto
{
    public string Token { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}

public sealed class CityListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Country { get; set; } = "";
    public string? Description { get; set; }
    public string? HeroImageUrl { get; set; }
}

public sealed class CityDetailDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Country { get; set; } = "";
    public string? Description { get; set; }
    public string? HeroImageUrl { get; set; }
    public int PlaceCount { get; set; }
    public int LocalProductCount { get; set; }
}

public sealed class PagedResultDto<T>
{
    public List<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    [JsonPropertyName("hasMore")]
    public bool HasMore { get; set; }
}

public sealed class PlaceListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class StayListItemDto
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public string PlaceName { get; set; } = "";
}

public sealed class LocalProductListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
}

public sealed class CreateFavoriteRequestDto
{
    public Guid PlaceId { get; set; }
}

public sealed class FavoriteDto
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public string PlaceName { get; set; } = "";
    public string CitySlug { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public sealed class CreateReviewRequestDto
{
    public Guid PlaceId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}

public sealed class ReviewDto
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public string UserEmail { get; set; } = "";
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
