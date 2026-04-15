namespace LocalFlow.Api.Entities;

public class PartnerLink
{
    public Guid Id { get; set; }
    public Guid? PlaceId { get; set; }
    public Guid? LocalProductListingId { get; set; }
    public LinkType LinkType { get; set; }
    public string Url { get; set; } = string.Empty;
    public bool IsAffiliate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public Place? Place { get; set; }
    public LocalProductListing? Listing { get; set; }
}
