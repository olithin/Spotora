using Dapper;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Qa.Db.Tests.Infrastructure;
using Qa.TestFramework.Database;

namespace Qa.Db.Tests.Tests.Cities;

[TestFixture]
[Category("DB")]
[Category("Regression")]
public sealed class CitiesSeedDbTests
{
    private ServiceProvider _provider = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp() => _provider = DbTestServices.CreateProvider();

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    [Category("Smoke")]
    public async Task Cities_seed_data_exists()
    {
        var factory = _provider.GetRequiredService<DbConnectionFactory>();
        await using var conn = factory.CreateConnection();
        await conn.OpenAsync();
        var count = await conn.QuerySingleAsync<int>(SpotoraDbQueries.CountCities);
        count.Should().BeGreaterThan(0);
    }

    [Test]
    public async Task Loutraki_city_exists()
    {
        var factory = _provider.GetRequiredService<DbConnectionFactory>();
        await using var conn = factory.CreateConnection();
        await conn.OpenAsync();
        var count = await conn.QuerySingleAsync<int>(SpotoraDbQueries.CountCityBySlug, new { slug = "loutraki" });
        count.Should().Be(1);
    }

    [Test]
    public async Task Kavala_city_exists()
    {
        var factory = _provider.GetRequiredService<DbConnectionFactory>();
        await using var conn = factory.CreateConnection();
        await conn.OpenAsync();
        var count = await conn.QuerySingleAsync<int>(SpotoraDbQueries.CountCityBySlug, new { slug = "kavala" });
        count.Should().Be(1);
    }
}
