namespace LocalFlow.Api.Entities;

public class OutboundClick
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public Guid CityId { get; set; }
    public Guid? PlaceId { get; set; }
    public Guid? LocalProductListingId { get; set; }
    public Guid? AffiliateOfferId { get; set; }
    public ClickType ClickType { get; set; }
    public string TargetUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
