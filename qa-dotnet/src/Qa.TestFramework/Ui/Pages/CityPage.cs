using OpenQA.Selenium;
using Qa.TestFramework.Constants;

namespace Qa.TestFramework.Ui.Pages;

/// <summary>City-scoped shell (dashboard route for a slug).</summary>
public sealed class CityPage : BasePage
{
    public CityPage(IWebDriver driver, TimeSpan defaultTimeout)
        : base(driver, defaultTimeout)
    {
    }

    public void OpenBySlug(string baseUrl, string citySlug)
    {
        var root = baseUrl.TrimEnd('/');
        Driver.Navigate().GoToUrl($"{root}/cities/{Uri.EscapeDataString(citySlug)}");
        _ = FindByTestId(TestIds.Sidebar);
    }
}
