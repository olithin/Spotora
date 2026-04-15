namespace LocalFlow.Api.Entities;

public class StayInfo
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public StayType StayType { get; set; }
    public decimal? PriceFrom { get; set; }
    public decimal? PriceTo { get; set; }
    public string? BookingUrl { get; set; }
    public string? DirectPhone { get; set; }
    public bool HasAvailabilityInfo { get; set; }

    public Place Place { get; set; } = null!;
}
