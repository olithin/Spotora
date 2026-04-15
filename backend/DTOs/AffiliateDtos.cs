namespace LocalFlow.Api.DTOs;

public record AffiliateOfferDto(
    Guid Id,
    string Title,
    string PartnerName,
    string ExternalUrl,
    string? Category,
    string? CommissionModel
);

public record AffiliateQueryParams
{
    public string? CitySlug { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
