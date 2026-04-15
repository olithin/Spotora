using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Services;
using LocalFlow.Api.Tests.Support;
using Moq;

namespace LocalFlow.Api.Tests.Services;

public class ReviewServiceTests
{
    [Fact]
    public async Task CreateAsync_persists_review_and_updates_average_rating()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var (_, place, user) = await TestSeeds.SeedCityPlaceUserAsync(db);
        var clock = new Mock<IDateTimeProvider>();
        var createdAt = new DateTime(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);
        clock.Setup(c => c.UtcNow).Returns(createdAt);

        var sut = new ReviewService(db, clock.Object);

        var dto = await sut.CreateAsync(user.Id, new CreateReviewRequest(place.Id, 5, "Great"));

        Assert.Equal(place.Id, dto.PlaceId);
        Assert.Equal(5, dto.Rating);
        Assert.Equal("Great", dto.Comment);
        Assert.Equal(user.Email, dto.UserEmail);

        var updatedPlace = await db.Places.AsNoTracking().SingleAsync(p => p.Id == place.Id);
        Assert.Equal(5.0, updatedPlace.AverageRating);
    }

    [Fact]
    public async Task CreateAsync_throws_when_user_already_reviewed_place()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var (_, place, user) = await TestSeeds.SeedCityPlaceUserAsync(db);
        var clock = Mock.Of<IDateTimeProvider>(c => c.UtcNow == DateTime.UtcNow);
        var sut = new ReviewService(db, clock);

        await sut.CreateAsync(user.Id, new CreateReviewRequest(place.Id, 4, null));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.CreateAsync(user.Id, new CreateReviewRequest(place.Id, 5, "Again")));

        Assert.Contains("already reviewed", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateAsync_throws_when_place_not_found()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var sut = new ReviewService(db, Mock.Of<IDateTimeProvider>());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            sut.CreateAsync(Guid.NewGuid(), new CreateReviewRequest(Guid.NewGuid(), 3, null)));
    }
}
