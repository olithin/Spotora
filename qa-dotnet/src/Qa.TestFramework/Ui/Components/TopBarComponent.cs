using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Qa.TestFramework.Ui.Components;

public sealed class TopBarComponent
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public TopBarComponent(IWebDriver driver, TimeSpan defaultTimeout)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, defaultTimeout);
    }

    public IWebElement Root
    {
        get
        {
            var by = By.CssSelector("header.topbar");
            _wait.Until(d =>
            {
                try
                {
                    return d.FindElement(by).Displayed;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
            return _driver.FindElement(by);
        }
    }
}
