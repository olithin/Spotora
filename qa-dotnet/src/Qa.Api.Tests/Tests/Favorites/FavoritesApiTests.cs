using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Qa.Api.Tests.Infrastructure;
using Qa.TestFramework.Builders;
using Qa.TestFramework.Config;
using Qa.TestFramework.Http;
using Qa.TestFramework.Models;
using System.Net;

namespace Qa.Api.Tests.Tests.Favorites;

[TestFixture]
[Category("API")]
[Category("Regression")]
public sealed class FavoritesApiTests
{
    private ServiceProvider _provider = null!;
    private AuthApiClient _auth = null!;
    private FavoritesApiClient _favorites = null!;
    private PlacesApiClient _places = null!;
    private AuthOptions _authOptions = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _provider = ApiTestServices.CreateProvider();
        _auth = _provider.GetRequiredService<AuthApiClient>();
        _favorites = _provider.GetRequiredService<FavoritesApiClient>();
        _places = _provider.GetRequiredService<PlacesApiClient>();
        _authOptions = _provider.GetRequiredService<IOptions<AuthOptions>>().Value;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    [Category("Smoke")]
    public async Task Get_my_favorites_when_authenticated_succeeds()
    {
        var login = new CredentialsBuilder()
            .WithEmail(_authOptions.TestUserEmail)
            .WithPassword(_authOptions.TestUserPassword)
            .BuildLogin();
        await _auth.LoginAsync(login);

        var (status, body) = await _favorites.GetMineAsync();

        status.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
    }

    [Test]
    public async Task Add_favorite_returns_created_or_conflict()
    {
        _auth.Logout();
        var login = new CredentialsBuilder()
            .WithEmail(_authOptions.TestUserEmail)
            .WithPassword(_authOptions.TestUserPassword)
            .BuildLogin();
        await _auth.LoginAsync(login);

        var (_, placesBody) = await _places.GetByCitySlugAsync("loutraki");
        var placeId = placesBody!.Data!.Items[0].Id;
        var request = new FavoriteRequestBuilder().ForPlace(placeId).Build();

        var (status, body) = await _favorites.AddAsync(request);

        status.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.Conflict);
        body.Should().NotBeNull();
        if (status == HttpStatusCode.Created)
            body!.Success.Should().BeTrue();
    }
}
