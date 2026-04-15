using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Qa.Api.Tests.Infrastructure;
using Qa.TestFramework.Builders;
using Qa.TestFramework.Config;
using Qa.TestFramework.Http;
using System.Net;

namespace Qa.Api.Tests.Tests.Reviews;

[TestFixture]
[Category("API")]
[Category("Regression")]
public sealed class ReviewsApiTests
{
    private ServiceProvider _provider = null!;
    private AuthApiClient _auth = null!;
    private ReviewsApiClient _reviews = null!;
    private PlacesApiClient _places = null!;
    private AuthOptions _authOptions = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _provider = ApiTestServices.CreateProvider();
        _auth = _provider.GetRequiredService<AuthApiClient>();
        _reviews = _provider.GetRequiredService<ReviewsApiClient>();
        _places = _provider.GetRequiredService<PlacesApiClient>();
        _authOptions = _provider.GetRequiredService<IOptions<AuthOptions>>().Value;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    public async Task Create_review_returns_created_or_conflict()
    {
        var login = new CredentialsBuilder()
            .WithEmail(_authOptions.TestUserEmail)
            .WithPassword(_authOptions.TestUserPassword)
            .BuildLogin();
        await _auth.LoginAsync(login);

        var (_, placesBody) = await _places.GetByCitySlugAsync("loutraki");
        var placeId = placesBody!.Data!.Items[0].Id;
        var request = new ReviewRequestBuilder()
            .ForPlace(placeId)
            .WithComment($"QA dotnet review {Guid.NewGuid():N}")
            .Build();

        var (status, body) = await _reviews.CreateAsync(request);

        status.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.Conflict);
        body.Should().NotBeNull();
        if (status == HttpStatusCode.Created)
            body!.Success.Should().BeTrue();
    }
}
