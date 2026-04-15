namespace LocalFlow.Api.Entities;

public class Place
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public PriceLevel? PriceLevel { get; set; }
    public double? AverageRating { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
    public Guid? OwnerUserId { get; set; }
    public MonetizationType MonetizationType { get; set; }
    public PublicLocationLevel PublicLocationLevel { get; set; }
    public DateTime CreatedAt { get; set; }

    public City City { get; set; } = null!;
    public User? OwnerUser { get; set; }
    public StayInfo? StayInfo { get; set; }
    public ICollection<PlaceCategory> PlaceCategories { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<Favorite> Favorites { get; set; } = [];
    public ICollection<Promotion> Promotions { get; set; } = [];
    public ICollection<OpeningHour> OpeningHours { get; set; } = [];
    public ICollection<PartnerLink> PartnerLinks { get; set; } = [];
}
