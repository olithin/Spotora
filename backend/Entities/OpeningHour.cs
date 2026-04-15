namespace LocalFlow.Api.Entities;

public class OpeningHour
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }
    public bool IsClosed { get; set; }

    public Place Place { get; set; } = null!;
}
