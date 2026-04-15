namespace LocalFlow.Api.DTOs;

public record StayDto(
    Guid Id,
    Guid PlaceId,
    string PlaceName,
    string? PlaceAddress,
    string StayType,
    decimal? PriceFrom,
    decimal? PriceTo,
    string? BookingUrl,
    string? DirectPhone,
    bool HasAvailabilityInfo,
    double? AverageRating
);

public record StayQueryParams
{
    public string? CitySlug { get; init; }
    public string? StayType { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
