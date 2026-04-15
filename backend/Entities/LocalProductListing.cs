namespace LocalFlow.Api.Entities;

public class LocalProductListing
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public SellerType SellerType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid ProductCategoryId { get; set; }
    public string? PriceText { get; set; }
    public string? AddressText { get; set; }
    public string? ApproximateArea { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? ExactAddress { get; set; }
    public string? ContactPhone { get; set; }
    public string? WhatsApp { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public bool IsVerified { get; set; }
    public bool IsActive { get; set; }
    public string? AvailabilityNotes { get; set; }
    public Guid? OwnerUserId { get; set; }
    public MonetizationType MonetizationType { get; set; }
    public PublicLocationLevel PublicLocationLevel { get; set; }
    public DateTime CreatedAt { get; set; }

    public City City { get; set; } = null!;
    public ProductCategory ProductCategory { get; set; } = null!;
    public User? OwnerUser { get; set; }
    public ICollection<ListingPhoto> Photos { get; set; } = [];
    public ICollection<PartnerLink> PartnerLinks { get; set; } = [];
    public ICollection<LeadRequest> LeadRequests { get; set; } = [];
    public ICollection<ContactReveal> ContactReveals { get; set; } = [];
    public ICollection<ReservationRequest> ReservationRequests { get; set; } = [];
    public ICollection<ListingReport> ListingReports { get; set; } = [];
}
