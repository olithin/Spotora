using LocalFlow.Api.Common;
using LocalFlow.Api.Data;
using LocalFlow.Api.Entities;

namespace LocalFlow.Api.Tests.Support;

internal static class TestSeeds
{
    /// <summary>
    /// Persists an active city, a user, and a place in that city (minimal valid graph).
    /// </summary>
    public static async Task<(City City, Place Place, User User)> SeedCityPlaceUserAsync(AppDbContext db)
    {
        var cityId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var placeId = Guid.NewGuid();

        var city = new City
        {
            Id = cityId,
            Name = "Test City",
            Slug = "test-city-" + cityId.ToString("N")[..8],
            Country = "GR",
            IsActive = true,
        };

        var user = new User
        {
            Id = userId,
            Email = $"user-{userId:N}@test.local",
            PasswordHash = "unused",
            Role = UserRole.Visitor,
            CreatedAt = DateTime.UtcNow,
        };

        db.Cities.Add(city);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var place = new Place
        {
            Id = placeId,
            CityId = cityId,
            Name = "Test Place",
            IsActive = true,
            IsFeatured = false,
            MonetizationType = MonetizationType.None,
            PublicLocationLevel = PublicLocationLevel.Exact,
            CreatedAt = DateTime.UtcNow,
            AverageRating = 4.0,
        };

        db.Places.Add(place);
        await db.SaveChangesAsync();

        return (city, place, user);
    }
}
