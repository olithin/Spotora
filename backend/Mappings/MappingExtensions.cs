using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;

namespace LocalFlow.Api.Mappings;

public static class MappingExtensions
{
    public static CityDto ToDto(this City city) => new(
        city.Id, city.Name, city.Slug, city.Country, city.Description, city.HeroImageUrl);

    public static CityDetailDto ToDetailDto(this City city) => new(
        city.Id, city.Name, city.Slug, city.Country, city.Description, city.HeroImageUrl,
        city.Places.Count, city.LocalProductListings.Count);

    public static PlaceDto ToDto(this Place place) => new(
        place.Id, place.Name, place.Description, place.Address,
        place.Latitude, place.Longitude,
        place.PriceLevel?.ToString(), place.AverageRating, place.IsFeatured,
        place.MonetizationType.ToString(),
        place.PlaceCategories.Select(pc => pc.Category.Name).ToList());

    public static PlaceDetailDto ToDetailDto(this Place place, DateTime utcNow) => new(
        place.Id, place.City.Slug, place.Name, place.Description, place.Address,
        place.Latitude, place.Longitude,
        place.PriceLevel?.ToString(), place.AverageRating, place.IsFeatured,
        place.MonetizationType.ToString(),
        place.PlaceCategories.Select(pc => pc.Category.Name).ToList(),
        place.StayInfo?.ToDto(place),
        place.Reviews.Select(r => r.ToDto()).ToList(),
        place.Promotions
            .Where(p => p.EndDate >= utcNow)
            .OrderByDescending(p => p.Priority)
            .Select(p => p.ToDto()).ToList(),
        place.OpeningHours.OrderBy(o => o.DayOfWeek).Select(o => o.ToDto()).ToList());

    public static StayDto ToDto(this StayInfo stay, Place? place = null)
    {
        var p = place ?? stay.Place;
        return new StayDto(stay.Id, stay.PlaceId, p.Name, p.Address,
            stay.StayType.ToString(), stay.PriceFrom, stay.PriceTo,
            stay.BookingUrl, stay.DirectPhone, stay.HasAvailabilityInfo, p.AverageRating);
    }

    // --- Local Product mappings with location/contact hiding ---

    public static LocalProductDto ToDto(this LocalProductListing l)
    {
        var (lat, lng, isExact) = ResolveLocation(l);
        return new LocalProductDto(
            l.Id, l.Title, l.Description, l.SellerType.ToString(),
            l.ProductCategory.Name, l.PriceText, l.ApproximateArea,
            lat, lng, isExact,
            l.IsVerified,
            l.SellerType == SellerType.VerifiedBusiness,
            l.MonetizationType.ToString(),
            l.Photos.OrderBy(p => p.SortOrder).Select(p => p.ImageUrl).ToList());
    }

    public static LocalProductDetailDto ToDetailDto(this LocalProductListing l)
    {
        var (lat, lng, isExact) = ResolveLocation(l);
        var showContact = l.SellerType == SellerType.VerifiedBusiness;

        return new LocalProductDetailDto(
            l.Id, l.City.Slug, l.Title, l.Description, l.SellerType.ToString(),
            l.ProductCategory.Name, l.PriceText, l.ApproximateArea,
            l.PublicLocationLevel >= PublicLocationLevel.Approximate ? l.AddressText : null,
            lat, lng, isExact,
            l.IsVerified,
            showContact,
            l.SellerType == SellerType.LocalSeller,
            l.MonetizationType.ToString(),
            showContact ? l.ContactPhone : null,
            showContact ? l.WhatsApp : null,
            l.FacebookUrl,
            l.InstagramUrl,
            l.AvailabilityNotes,
            l.Photos.OrderBy(p => p.SortOrder).Select(p => p.ImageUrl).ToList(),
            l.CreatedAt);
    }

    private static (double? Lat, double? Lng, bool IsExact) ResolveLocation(LocalProductListing l) =>
        l.PublicLocationLevel switch
        {
            PublicLocationLevel.Exact => (l.Latitude, l.Longitude, true),
            PublicLocationLevel.Approximate when l.Latitude.HasValue && l.Longitude.HasValue =>
                (Math.Round(l.Latitude.Value, 2), Math.Round(l.Longitude.Value, 2), false),
            _ => (null, null, false)
        };

    public static ReviewDto ToDto(this Review r) => new(
        r.Id, r.PlaceId, r.User.Email, r.Rating, r.Comment, r.CreatedAt);

    public static FavoriteDto ToDto(this Favorite f) => new(
        f.Id, f.PlaceId, f.Place.Name, f.Place.City.Slug, f.CreatedAt);

    public static PromotionDto ToDto(this Promotion p) => new(
        p.Id, p.Title, p.Description, p.StartDate, p.EndDate, p.IsSponsored);

    public static OpeningHourDto ToDto(this OpeningHour oh) => new(
        oh.DayOfWeek.ToString(),
        oh.IsClosed ? null : oh.OpenTime.ToString("HH:mm"),
        oh.IsClosed ? null : oh.CloseTime.ToString("HH:mm"),
        oh.IsClosed);
}
