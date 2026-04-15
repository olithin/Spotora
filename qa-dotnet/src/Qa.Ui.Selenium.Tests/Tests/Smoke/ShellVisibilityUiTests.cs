using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using OpenQA.Selenium;
using Qa.TestFramework.Config;
using Qa.TestFramework.Ui.Components;
using Qa.TestFramework.Ui;
using Qa.Ui.Selenium.Tests.Infrastructure;

namespace Qa.Ui.Selenium.Tests.Tests.Smoke;

[TestFixture]
[Category("UI")]
[Category("Smoke")]
public sealed class ShellVisibilityUiTests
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
    public void Key_chrome_elements_visible_after_login()
    {
        using var driver = _factory.CreateWebDriver();
        var timeout = _factory.DefaultTimeout();
        UiTestAuthFlow.LoginAndWaitForShell(driver, timeout, _baseUrl, _auth.TestUserEmail, _auth.TestUserPassword);
        UiTestAuthFlow.OpenCityDashboard(driver, timeout, _baseUrl, "loutraki");

        new SidebarComponent(driver, timeout).SidebarRoot.Displayed.Should().BeTrue();
        new CitySwitcherComponent(driver, timeout).SwitcherRoot.Displayed.Should().BeTrue();
        new SearchBarComponent(driver, timeout).Input.Displayed.Should().BeTrue();
        new TopBarComponent(driver, timeout).Root.Displayed.Should().BeTrue();
    }
}
