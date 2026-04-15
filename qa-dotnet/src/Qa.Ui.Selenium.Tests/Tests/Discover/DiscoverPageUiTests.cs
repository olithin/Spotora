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

namespace Qa.Ui.Selenium.Tests.Tests.Discover;

[TestFixture]
[Category("UI")]
[Category("Regression")]
public sealed class DiscoverPageUiTests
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

    private void LoginAndOpenCity(IWebDriver driver)
    {
        var timeout = _factory.DefaultTimeout();
        UiTestAuthFlow.LoginAndWaitForShell(driver, timeout, _baseUrl, _auth.TestUserEmail, _auth.TestUserPassword);
        UiTestAuthFlow.OpenCityDashboard(driver, timeout, _baseUrl, "loutraki");
    }

    [Test]
    public void Open_discover_page_shows_filter_panel()
    {
        using var driver = _factory.CreateWebDriver();
        LoginAndOpenCity(driver);
        var sidebar = new SidebarComponent(driver, _factory.DefaultTimeout());
        sidebar.ClickDiscover();

        var discover = new DiscoverPage(driver, _factory.DefaultTimeout());
        discover.IsLoaded().Should().BeTrue();
        new FilterPanelComponent(driver, _factory.DefaultTimeout()).Root.Displayed.Should().BeTrue();
    }
}
