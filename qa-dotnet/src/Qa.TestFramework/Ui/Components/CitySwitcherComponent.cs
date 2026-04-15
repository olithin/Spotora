using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Qa.TestFramework.Constants;

namespace Qa.TestFramework.Ui.Components;

public sealed class CitySwitcherComponent : BasePage
{
    public CitySwitcherComponent(IWebDriver driver, TimeSpan defaultTimeout)
        : base(driver, defaultTimeout)
    {
    }

    public IWebElement SwitcherRoot => FindByTestId(TestIds.CitySwitcher);

    public void SelectCityBySlug(string slug)
    {
        var root = FindByTestId(TestIds.CitySwitcher);
        var select = root.FindElement(By.TagName("select"));
        new SelectElement(select).SelectByValue(slug);
    }
}
