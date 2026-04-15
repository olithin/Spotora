using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Qa.TestFramework.Ui.Pages;

public sealed class DiscoverPage
{
    private readonly WebDriverWait _wait;

    public DiscoverPage(IWebDriver driver, TimeSpan defaultTimeout) =>
        _wait = new WebDriverWait(driver, defaultTimeout);

    public bool IsLoaded()
    {
        try
        {
            return _wait.Until(d =>
            {
                var els = d.FindElements(By.CssSelector(".discover-page"));
                return els.Count > 0 && els[0].Displayed;
            });
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }
}
