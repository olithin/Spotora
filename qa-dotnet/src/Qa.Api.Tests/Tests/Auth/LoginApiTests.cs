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

namespace Qa.Api.Tests.Tests.Auth;

[TestFixture]
[Category("API")]
[Category("Auth")]
public sealed class LoginApiTests
{
    private ServiceProvider _provider = null!;
    private AuthApiClient _auth = null!;
    private AuthOptions _authOptions = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _provider = ApiTestServices.CreateProvider();
        _auth = _provider.GetRequiredService<AuthApiClient>();
        _authOptions = _provider.GetRequiredService<IOptions<AuthOptions>>().Value;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public async Task Login_with_valid_credentials_returns_token()
    {
        var request = new CredentialsBuilder()
            .WithEmail(_authOptions.TestUserEmail)
            .WithPassword(_authOptions.TestUserPassword)
            .BuildLogin();

        var (status, body) = await _auth.LoginAsync(request);

        status.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body!.Success.Should().BeTrue();
        body.Data.Should().NotBeNull();
        body.Data!.Token.Should().NotBeNullOrWhiteSpace();
        body.Data.Email.Should().Be(_authOptions.TestUserEmail);
    }

    [Test]
    [Category("Regression")]
    public async Task Login_with_invalid_credentials_returns_unauthorized()
    {
        _auth.Logout();
        var request = new CredentialsBuilder()
            .WithEmail("not-a-real-user@spotora.test")
            .WithPassword("WrongPassword!123")
            .BuildLogin();

        var (status, body) = await _auth.LoginAsync(request, captureTokenOnSuccess: false);

        status.Should().Be(HttpStatusCode.Unauthorized);
        body.Should().NotBeNull();
        body!.Success.Should().BeFalse();
        (body.Message ?? "").ToLowerInvariant().Should().MatchRegex("invalid|password");
    }
}
