using LocalFlow.Api.Common;
using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Services;
using LocalFlow.Api.Tests.Support;
using Moq;

namespace LocalFlow.Api.Tests.Services;

public class FavoriteServiceTests
{
    [Fact]
    public async Task CreateAsync_adds_favorite_and_returns_dto()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var (city, place, user) = await TestSeeds.SeedCityPlaceUserAsync(db);
        var clock = new Mock<IDateTimeProvider>();
        var createdAt = new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc);
        clock.Setup(c => c.UtcNow).Returns(createdAt);

        var sut = new FavoriteService(db, clock.Object);

        var dto = await sut.CreateAsync(user.Id, new CreateFavoriteRequest(place.Id));

        Assert.Equal(place.Id, dto.PlaceId);
        Assert.Equal(place.Name, dto.PlaceName);
        Assert.Equal(city.Slug, dto.CitySlug);
        Assert.Equal(createdAt, dto.CreatedAt);
        Assert.True(await db.Favorites.AnyAsync(f => f.UserId == user.Id && f.PlaceId == place.Id));
    }

    [Fact]
    public async Task CreateAsync_throws_when_duplicate()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var (_, place, user) = await TestSeeds.SeedCityPlaceUserAsync(db);
        var clock = Mock.Of<IDateTimeProvider>(c => c.UtcNow == DateTime.UtcNow);
        var sut = new FavoriteService(db, clock);

        await sut.CreateAsync(user.Id, new CreateFavoriteRequest(place.Id));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.CreateAsync(user.Id, new CreateFavoriteRequest(place.Id)));

        Assert.Contains("already", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateAsync_throws_when_place_missing()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var sut = new FavoriteService(db, Mock.Of<IDateTimeProvider>());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            sut.CreateAsync(Guid.NewGuid(), new CreateFavoriteRequest(Guid.NewGuid())));
    }

    [Fact]
    public async Task GetByUserAsync_returns_favorites_newest_first()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var (_, place, user) = await TestSeeds.SeedCityPlaceUserAsync(db);
        var clock = new Mock<IDateTimeProvider>();
        var t1 = DateTime.UtcNow.AddMinutes(-10);
        var t2 = DateTime.UtcNow;
        clock.SetupSequence(c => c.UtcNow).Returns(t1).Returns(t2);

        var sut = new FavoriteService(db, clock.Object);
        await sut.CreateAsync(user.Id, new CreateFavoriteRequest(place.Id));

        var place2 = new Place
        {
            Id = Guid.NewGuid(),
            CityId = place.CityId,
            Name = "Second",
            IsActive = true,
            IsFeatured = false,
            MonetizationType = MonetizationType.None,
            PublicLocationLevel = PublicLocationLevel.Exact,
            CreatedAt = DateTime.UtcNow,
        };
        db.Places.Add(place2);
        await db.SaveChangesAsync();

        await sut.CreateAsync(user.Id, new CreateFavoriteRequest(place2.Id));

        var list = await sut.GetByUserAsync(user.Id);

        Assert.Equal(2, list.Count);
        Assert.Equal("Second", list[0].PlaceName);
        Assert.Equal(place.Name, list[1].PlaceName);
    }
}
