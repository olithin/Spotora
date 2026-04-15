namespace LocalFlow.Api.Entities;

public class PlaceCategory
{
    public Guid PlaceId { get; set; }
    public Guid CategoryId { get; set; }

    public Place Place { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
