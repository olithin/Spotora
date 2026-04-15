namespace LocalFlow.Api.Entities;

public class ListingSuggestion
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public Guid? SubmittedByUserId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string? ProductType { get; set; }
    public string? ContactInfo { get; set; }
    public string? Notes { get; set; }
    public SuggestionStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public City City { get; set; } = null!;
}
