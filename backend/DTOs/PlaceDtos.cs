namespace LocalFlow.Api.DTOs;

public record PlaceDto(
    Guid Id,
    string Name,
    string? Description,
    string? Address,
    double? Latitude,
    double? Longitude,
    string? PriceLevel,
    double? AverageRating,
    bool IsFeatured,
    string MonetizationType,
    List<string> Categories
);

public record PlaceDetailDto(
    Guid Id,
    string CitySlug,
    string Name,
    string? Description,
    string? Address,
    double? Latitude,
    double? Longitude,
    string? PriceLevel,
    double? AverageRating,
    bool IsFeatured,
    string MonetizationType,
    List<string> Categories,
    StayDto? StayInfo,
    List<ReviewDto> Reviews,
    List<PromotionDto> ActivePromotions,
    List<OpeningHourDto> OpeningHours
);

public record PlaceQueryParams
{
    public string? CitySlug { get; init; }
    public string? CategorySlug { get; init; }
    public bool? IsFeatured { get; init; }
    public string? Search { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public record PromotionDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime StartDate,
    DateTime EndDate,
    bool IsSponsored
);

public record OpeningHourDto(
    string DayOfWeek,
    string? OpenTime,
    string? CloseTime,
    bool IsClosed
);
