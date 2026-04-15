using OpenQA.Selenium;
using Qa.TestFramework.Constants;

namespace Qa.TestFramework.Ui.Components;

public sealed class SidebarComponent : BasePage
{
    public SidebarComponent(IWebDriver driver, TimeSpan defaultTimeout)
        : base(driver, defaultTimeout)
    {
    }

    public IWebElement SidebarRoot => FindByTestId(TestIds.Sidebar);

    public void ClickDiscover() => FindByTestId(TestIds.NavDiscover).Click();

    public void ClickStay() => FindByTestId(TestIds.NavStay).Click();

    public void ClickBuyLocal() => FindByTestId(TestIds.NavBuyLocal).Click();

    public void ClickFavorites() => FindByTestId(TestIds.NavFavorites).Click();

    public void ClickLogin() => FindByTestId(TestIds.NavLogin).Click();

    public void ClickDashboard() => FindByTestId(TestIds.NavDashboard).Click();
}
