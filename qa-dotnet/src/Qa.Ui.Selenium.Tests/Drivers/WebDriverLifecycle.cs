using OpenQA.Selenium;

namespace Qa.Ui.Selenium.Tests.Drivers;

public static class WebDriverLifecycle
{
    public static void SafeQuit(IWebDriver? driver)
    {
        if (driver is null) return;
        try
        {
            driver.Quit();
        }
        catch
        {
            // Best-effort cleanup for flaky driver shutdown.
        }
    }
}
