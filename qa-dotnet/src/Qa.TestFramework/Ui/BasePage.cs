using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Qa.TestFramework.Ui;

public abstract class BasePage
{
    protected BasePage(IWebDriver driver, TimeSpan defaultTimeout)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, defaultTimeout);
    }

    protected IWebDriver Driver { get; }

    protected WebDriverWait Wait { get; }

    protected IWebElement FindByTestId(string testId)
    {
        var by = By.CssSelector($"[data-testid='{testId}']");
        Wait.Until(d => IsDisplayed(d, by));
        return Driver.FindElement(by);
    }

    private static bool IsDisplayed(ISearchContext context, By by)
    {
        try
        {
            var el = context.FindElement(by);
            return el.Displayed;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }
}
