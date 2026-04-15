namespace LocalFlow.Api.Entities;

public class SellerSubscription
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid SellerPlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }

    public User User { get; set; } = null!;
    public SellerPlan SellerPlan { get; set; } = null!;
}
