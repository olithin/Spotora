using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Qa.TestFramework.Ui.Pages;

namespace Qa.Ui.Selenium.Tests.Infrastructure;

/// <summary>Shared Selenium steps so UI tests stay thin and consistent.</summary>
internal static class UiTestAuthFlow
{
    /// <summary>Logs in and waits until the city shell or dashboard route is visible.</summary>
    public static void LoginAndWaitForShell(IWebDriver driver, TimeSpan timeout, string baseUrl, string email, string password)
    {
        var login = new LoginPage(driver, timeout);
        login.Navigate(baseUrl);
        login.SubmitLogin(email, password);

        var wait = new WebDriverWait(driver, timeout);
        wait.Until(d =>
            d.Url.Contains("/cities/", StringComparison.OrdinalIgnoreCase) ||
            d.FindElements(By.CssSelector("[data-testid='sidebar']")).Any(e => e.Displayed));
    }

    /// <summary>After login, opens a city dashboard route.</summary>
    public static void OpenCityDashboard(IWebDriver driver, TimeSpan timeout, string baseUrl, string citySlug) =>
        new CityPage(driver, timeout).OpenBySlug(baseUrl, citySlug);
}
