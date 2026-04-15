using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Qa.TestFramework.Config;
using Qa.TestFramework.Ui;
using Qa.Ui.Selenium.Tests.Infrastructure;

namespace Qa.Ui.Selenium.Tests.Tests.Auth;

[TestFixture]
[Category("UI")]
[Category("Auth")]
[Category("Smoke")]
public sealed class LoginUiTests
{
    private ServiceProvider _provider = null!;
    private WebDriverFactory _factory = null!;
    private string _baseUrl = null!;
    private AuthOptions _auth = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _provider = UiTestServices.CreateProvider();
        _factory = _provider.GetRequiredService<WebDriverFactory>();
        _baseUrl = _provider.GetRequiredService<IOptions<UiOptions>>().Value.BaseUrl.TrimEnd('/');
        _auth = _provider.GetRequiredService<IOptions<AuthOptions>>().Value;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => _provider.Dispose();

    [Test]
    public void Login_with_valid_user_navigates_into_app()
    {
        using var driver = _factory.CreateWebDriver();
        var timeout = _factory.DefaultTimeout();
        UiTestAuthFlow.LoginAndWaitForShell(driver, timeout, _baseUrl, _auth.TestUserEmail, _auth.TestUserPassword);
        driver.Url.Should().Contain("/cities/");
    }
}
