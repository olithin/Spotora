namespace LocalFlow.Api.Entities;

public class ListingPhoto
{
    public Guid Id { get; set; }
    public Guid LocalProductListingId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public LocalProductListing Listing { get; set; } = null!;
}
