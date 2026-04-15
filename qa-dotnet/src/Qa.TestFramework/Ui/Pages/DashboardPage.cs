using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Qa.TestFramework.Constants;

namespace Qa.TestFramework.Ui.Pages;

public sealed class DashboardPage : BasePage
{
    public DashboardPage(IWebDriver driver, TimeSpan defaultTimeout)
        : base(driver, defaultTimeout)
    {
    }

    public void OpenForCity(string baseUrl, string citySlug)
    {
        var root = baseUrl.TrimEnd('/');
        Driver.Navigate().GoToUrl($"{root}/cities/{Uri.EscapeDataString(citySlug)}");
        Wait.Until(d => d.FindElement(By.CssSelector($"[data-testid='{TestIds.Sidebar}']")).Displayed);
    }

    public bool IsLoaded() =>
        Driver.FindElements(By.CssSelector($"[data-testid='{TestIds.Sidebar}']")).Any(e => e.Displayed);
}
