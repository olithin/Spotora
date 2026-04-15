namespace LocalFlow.Api.DTOs;

public record CreateListingSuggestionRequest(
    Guid CityId,
    string SellerName,
    string? ProductType,
    string? ContactInfo,
    string? Notes
);

public record ListingSuggestionDto(Guid Id, string Status, DateTime CreatedAt);

public record CreateListingReportRequest(
    Guid LocalProductListingId,
    string Reason
);

public record ListingReportDto(Guid Id, DateTime CreatedAt);
