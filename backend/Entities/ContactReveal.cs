namespace LocalFlow.Api.Entities;

public class ContactReveal
{
    public Guid Id { get; set; }
    public Guid LocalProductListingId { get; set; }
    public Guid? UserId { get; set; }
    public string RevealType { get; set; } = string.Empty;
    public ContactRevealStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public LocalProductListing Listing { get; set; } = null!;
}
