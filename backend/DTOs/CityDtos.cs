namespace LocalFlow.Api.DTOs;

public record CityDto(
    Guid Id,
    string Name,
    string Slug,
    string Country,
    string? Description,
    string? HeroImageUrl
);

public record CityDetailDto(
    Guid Id,
    string Name,
    string Slug,
    string Country,
    string? Description,
    string? HeroImageUrl,
    int PlaceCount,
    int LocalProductCount
);
