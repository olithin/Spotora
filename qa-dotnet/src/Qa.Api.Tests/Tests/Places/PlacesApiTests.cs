using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Qa.Api.Tests.Infrastructure;
using Qa.TestFramework.Http;
using System.Net;

namespace Qa.Api.Tests.Tests.Places;

[TestFixture]
[Category("API")]
[Category("Regression")]
public sealed class PlacesApiTests
{
    private ServiceProvider _provider = null!;
    private PlacesApiClient _places = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _provider = ApiTestServices.CreateProvider();
        _places = _provider.GetRequiredService<PlacesApiClient>();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    [Category("Smoke")]
    public async Task Get_places_by_city_slug_returns_items()
    {
        var (status, body) = await _places.GetByCitySlugAsync("loutraki");

        status.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
        body.Data!.Items.Should().NotBeEmpty();
    }
}
