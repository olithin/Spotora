namespace LocalFlow.Api.Entities;

public class ListingReport
{
    public Guid Id { get; set; }
    public Guid LocalProductListingId { get; set; }
    public Guid? UserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public LocalProductListing Listing { get; set; } = null!;
}
