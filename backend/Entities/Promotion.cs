namespace LocalFlow.Api.Entities;

public class Promotion
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsSponsored { get; set; }
    public int Priority { get; set; }

    public Place Place { get; set; } = null!;
}
