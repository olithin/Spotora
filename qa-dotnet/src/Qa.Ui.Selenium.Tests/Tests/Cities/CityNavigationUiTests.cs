using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using OpenQA.Selenium;
using Qa.TestFramework.Config;
using Qa.TestFramework.Ui.Components;
using Qa.TestFramework.Ui.Pages;
using Qa.TestFramework.Ui;
using Qa.Ui.Selenium.Tests.Infrastructure;

namespace Qa.Ui.Selenium.Tests.Tests.Cities;

[TestFixture]
[Category("UI")]
[Category("Regression")]
public sealed class CityNavigationUiTests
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
    public void Open_city_by_slug_loads_sidebar()
    {
        using var driver = _factory.CreateWebDriver();
        UiTestAuthFlow.LoginAndWaitForShell(driver, _factory.DefaultTimeout(), _baseUrl, _auth.TestUserEmail, _auth.TestUserPassword);
        var city = new CityPage(driver, _factory.DefaultTimeout());
        city.OpenBySlug(_baseUrl, "loutraki");
        driver.Url.Should().Contain("/cities/loutraki");
    }

    [Test]
    public void Switch_between_Loutraki_and_Kavala_updates_context()
    {
        using var driver = _factory.CreateWebDriver();
        UiTestAuthFlow.LoginAndWaitForShell(driver, _factory.DefaultTimeout(), _baseUrl, _auth.TestUserEmail, _auth.TestUserPassword);
        var city = new CityPage(driver, _factory.DefaultTimeout());
        city.OpenBySlug(_baseUrl, "loutraki");

        var switcher = new CitySwitcherComponent(driver, _factory.DefaultTimeout());
        switcher.SelectCityBySlug("kavala");

        var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, _factory.DefaultTimeout());
        wait.Until(d => d.Url.Contains("kavala", StringComparison.OrdinalIgnoreCase));
        driver.Url.Should().Contain("kavala");
    }
}
