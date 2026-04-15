namespace LocalFlow.Api.DTOs;

public record LocalProductDto(
    Guid Id,
    string Title,
    string? Description,
    string SellerType,
    string ProductCategory,
    string? PriceText,
    string? ApproximateArea,
    double? Latitude,
    double? Longitude,
    bool IsLocationExact,
    bool IsVerified,
    bool IsContactAvailable,
    string MonetizationType,
    List<string> PhotoUrls
);

public record LocalProductDetailDto(
    Guid Id,
    string CitySlug,
    string Title,
    string? Description,
    string SellerType,
    string ProductCategory,
    string? PriceText,
    string? ApproximateArea,
    string? AddressText,
    double? Latitude,
    double? Longitude,
    bool IsLocationExact,
    bool IsVerified,
    bool IsContactAvailable,
    bool RequiresLeadRequest,
    string MonetizationType,
    string? ContactPhone,
    string? WhatsApp,
    string? FacebookUrl,
    string? InstagramUrl,
    string? AvailabilityNotes,
    List<string> PhotoUrls,
    DateTime CreatedAt
);

public record LocalProductQueryParams
{
    public string? CitySlug { get; init; }
    public string? ProductCategorySlug { get; init; }
    public bool? IsVerified { get; init; }
    public string? SellerType { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
