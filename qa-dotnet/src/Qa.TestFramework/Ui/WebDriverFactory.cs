using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Qa.TestFramework.Config;

namespace Qa.TestFramework.Ui;

public sealed class WebDriverFactory
{
    private readonly UiOptions _options;

    public WebDriverFactory(IOptions<UiOptions> options) => _options = options.Value;

    public IWebDriver CreateWebDriver()
    {
        var browser = _options.Browser.Trim().ToLowerInvariant();
        if (browser is not ("chrome" or "chromium"))
            throw new NotSupportedException($"Browser '{_options.Browser}' is not supported. Use 'chrome'.");

        var chromeOptions = new ChromeOptions();
        if (_options.Headless)
            chromeOptions.AddArgument("--headless=new");

        chromeOptions.AddArgument("--window-size=1280,900");
        chromeOptions.AddArgument("--disable-gpu");
        chromeOptions.AddArgument("--no-sandbox");

        return new ChromeDriver(chromeOptions);
    }

    public TimeSpan DefaultTimeout() => TimeSpan.FromSeconds(Math.Clamp(_options.TimeoutSeconds, 5, 120));
}
