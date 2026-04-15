using Dapper;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Qa.Db.Tests.Infrastructure;
using Qa.TestFramework.Builders;
using Qa.TestFramework.Config;
using Qa.TestFramework.Database;
using Qa.TestFramework.Http;
using System.Net;

namespace Qa.Db.Tests.Tests.Reviews;

[TestFixture]
[Category("DB")]
[Category("Regression")]
public sealed class ReviewPersistenceDbTests
{
    private ServiceProvider _provider = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp() => _provider = DbTestServices.CreateProvider();

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    public async Task Review_persisted_after_api_create()
    {
        var auth = _provider.GetRequiredService<AuthApiClient>();
        var places = _provider.GetRequiredService<PlacesApiClient>();
        var reviews = _provider.GetRequiredService<ReviewsApiClient>();
        var db = _provider.GetRequiredService<DbConnectionFactory>();
        var authOptions = _provider.GetRequiredService<IOptions<AuthOptions>>().Value;
        var email = authOptions.TestUserEmail;

        await auth.LoginAsync(new CredentialsBuilder().WithEmail(email).WithPassword(authOptions.TestUserPassword).BuildLogin());

        var (_, placesBody) = await places.GetByCitySlugAsync("loutraki");
        var placeId = placesBody!.Data!.Items[0].Id;
        var request = new ReviewRequestBuilder()
            .ForPlace(placeId)
            .WithComment($"db qa review {Guid.NewGuid():N}")
            .Build();

        var (status, _) = await reviews.CreateAsync(request);
        status.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.Conflict);

        await using var conn = db.CreateConnection();
        await conn.OpenAsync();
        var count = await conn.QuerySingleAsync<int>(SpotoraDbQueries.CountReviewsForUserEmail, new { email });
        count.Should().BeGreaterThan(0);
    }
}
