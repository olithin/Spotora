using LocalFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<PlaceCategory> PlaceCategories => Set<PlaceCategory>();
    public DbSet<StayInfo> StayInfos => Set<StayInfo>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<LocalProductListing> LocalProductListings => Set<LocalProductListing>();
    public DbSet<ListingPhoto> ListingPhotos => Set<ListingPhoto>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<OpeningHour> OpeningHours => Set<OpeningHour>();
    public DbSet<AffiliateOffer> AffiliateOffers => Set<AffiliateOffer>();
    public DbSet<PartnerLink> PartnerLinks => Set<PartnerLink>();
    public DbSet<OutboundClick> OutboundClicks => Set<OutboundClick>();
    public DbSet<LeadRequest> LeadRequests => Set<LeadRequest>();
    public DbSet<ContactReveal> ContactReveals => Set<ContactReveal>();
    public DbSet<ReservationRequest> ReservationRequests => Set<ReservationRequest>();
    public DbSet<SellerPlan> SellerPlans => Set<SellerPlan>();
    public DbSet<SellerSubscription> SellerSubscriptions => Set<SellerSubscription>();
    public DbSet<ListingSuggestion> ListingSuggestions => Set<ListingSuggestion>();
    public DbSet<ListingReport> ListingReports => Set<ListingReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
