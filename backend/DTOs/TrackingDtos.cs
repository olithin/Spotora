namespace LocalFlow.Api.DTOs;

public record CreateOutboundClickRequest(
    Guid CityId,
    Guid? PlaceId,
    Guid? LocalProductListingId,
    Guid? AffiliateOfferId,
    string ClickType,
    string TargetUrl
);

public record OutboundClickDto(Guid Id, DateTime CreatedAt);
