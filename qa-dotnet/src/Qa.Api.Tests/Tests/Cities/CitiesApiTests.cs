using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Qa.Api.Tests.Infrastructure;
using Qa.TestFramework.Http;
using System.Net;

namespace Qa.Api.Tests.Tests.Cities;

[TestFixture]
[Category("API")]
[Category("Regression")]
public sealed class CitiesApiTests
{
    private ServiceProvider _provider = null!;
    private CitiesApiClient _cities = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _provider = ApiTestServices.CreateProvider();
        _cities = _provider.GetRequiredService<CitiesApiClient>();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    [Category("Smoke")]
    public async Task Get_all_cities_returns_success()
    {
        var (status, body) = await _cities.GetAllAsync();

        status.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
        body.Data!.Should().NotBeEmpty();
    }

    [Test]
    [Category("Smoke")]
    public async Task Get_city_by_slug_returns_success()
    {
        var (status, body) = await _cities.GetBySlugAsync("loutraki");

        status.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
        body.Data!.Slug.Should().Be("loutraki");
    }
}
