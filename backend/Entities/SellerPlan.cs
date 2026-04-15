namespace LocalFlow.Api.Entities;

public class SellerPlan
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool CanBeFeatured { get; set; }
    public bool CanHaveVerifiedBadge { get; set; }
    public int MaxPhotos { get; set; }
    public int PriorityBoost { get; set; }
    public bool IsActive { get; set; }

    public ICollection<SellerSubscription> Subscriptions { get; set; } = [];
}
