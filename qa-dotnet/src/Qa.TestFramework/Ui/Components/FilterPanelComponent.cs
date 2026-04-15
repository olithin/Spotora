using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Qa.TestFramework.Ui.Components;

/// <summary>Discover filter row (category / price / rating chips).</summary>
public sealed class FilterPanelComponent
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public FilterPanelComponent(IWebDriver driver, TimeSpan defaultTimeout)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, defaultTimeout);
    }

    public IWebElement Root =>
        _wait.Until(d =>
        {
            try
            {
                var el = d.FindElement(By.CssSelector(".discover-page__filters"));
                return el.Displayed ? el : null!;
            }
            catch (NoSuchElementException)
            {
                return null!;
            }
        });
}
