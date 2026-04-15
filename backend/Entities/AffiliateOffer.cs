namespace LocalFlow.Api.Entities;

public class AffiliateOffer
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public Guid? PlaceId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PartnerName { get; set; } = string.Empty;
    public string ExternalUrl { get; set; } = string.Empty;
    public string? Category { get; set; }
    public bool IsActive { get; set; }
    public string? CommissionModel { get; set; }
    public DateTime CreatedAt { get; set; }

    public City City { get; set; } = null!;
    public Place? Place { get; set; }
}
