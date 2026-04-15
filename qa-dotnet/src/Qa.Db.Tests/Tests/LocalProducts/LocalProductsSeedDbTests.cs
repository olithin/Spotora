using Dapper;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Qa.Db.Tests.Infrastructure;
using Qa.TestFramework.Database;

namespace Qa.Db.Tests.Tests.LocalProducts;

[TestFixture]
[Category("DB")]
[Category("Regression")]
public sealed class LocalProductsSeedDbTests
{
    private ServiceProvider _provider = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp() => _provider = DbTestServices.CreateProvider();

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    public async Task Local_product_listings_exist_for_seeded_city()
    {
        var factory = _provider.GetRequiredService<DbConnectionFactory>();
        await using var conn = factory.CreateConnection();
        await conn.OpenAsync();
        var count = await conn.QuerySingleAsync<int>(SpotoraDbQueries.CountLocalProductsForCitySlug, new { slug = "loutraki" });
        count.Should().BeGreaterThan(0);
    }
}
