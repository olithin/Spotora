using LocalFlow.Api.Data;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Services;
using LocalFlow.Api.Tests.Support;

namespace LocalFlow.Api.Tests.Services;

public class CityServiceTests
{
    [Fact]
    public async Task GetAllAsync_returns_only_active_cities_ordered_by_name()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var idActive = Guid.NewGuid();
        var idInactive = Guid.NewGuid();
        db.Cities.AddRange(
            new City
            {
                Id = idInactive,
                Name = "Alpha Inactive",
                Slug = "alpha-in-" + idInactive.ToString("N")[..6],
                Country = "GR",
                IsActive = false,
            },
            new City
            {
                Id = idActive,
                Name = "Bravo Active",
                Slug = "bravo-" + idActive.ToString("N")[..6],
                Country = "GR",
                IsActive = true,
            });
        await db.SaveChangesAsync();

        var sut = new CityService(db);
        var list = await sut.GetAllAsync();

        Assert.Single(list);
        Assert.Equal("Bravo Active", list[0].Name);
    }

    [Fact]
    public async Task GetBySlugAsync_returns_null_when_city_inactive()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var slug = "gone-" + Guid.NewGuid().ToString("N")[..8];
        db.Cities.Add(new City
        {
            Id = Guid.NewGuid(),
            Name = "Ghost",
            Slug = slug,
            Country = "GR",
            IsActive = false,
        });
        await db.SaveChangesAsync();

        var sut = new CityService(db);

        Assert.Null(await sut.GetBySlugAsync(slug));
    }

    [Fact]
    public async Task GetBySlugAsync_returns_detail_when_active()
    {
        await using var db = InMemoryDatabase.CreateContext();
        var (city, _, _) = await TestSeeds.SeedCityPlaceUserAsync(db);

        var sut = new CityService(db);
        var detail = await sut.GetBySlugAsync(city.Slug);

        Assert.NotNull(detail);
        Assert.Equal(city.Name, detail.Name);
        Assert.Equal(1, detail.PlaceCount);
    }
}
