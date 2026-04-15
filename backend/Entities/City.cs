namespace LocalFlow.Api.Entities;

public class City
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? HeroImageUrl { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Place> Places { get; set; } = [];
    public ICollection<LocalProductListing> LocalProductListings { get; set; } = [];
    public ICollection<AffiliateOffer> AffiliateOffers { get; set; } = [];
}
