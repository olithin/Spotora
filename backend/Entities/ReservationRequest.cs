namespace LocalFlow.Api.Entities;

public class ReservationRequest
{
    public Guid Id { get; set; }
    public Guid LocalProductListingId { get; set; }
    public Guid? UserId { get; set; }
    public DateTime? RequestedDate { get; set; }
    public int? RequestedQuantity { get; set; }
    public string? Notes { get; set; }
    public ReservationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public LocalProductListing Listing { get; set; } = null!;
}
