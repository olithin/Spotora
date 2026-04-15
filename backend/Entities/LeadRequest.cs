namespace LocalFlow.Api.Entities;

public class LeadRequest
{
    public Guid Id { get; set; }
    public Guid LocalProductListingId { get; set; }
    public Guid? UserId { get; set; }
    public string ContactMethod { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public LeadStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public LocalProductListing Listing { get; set; } = null!;
}
