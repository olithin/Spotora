using OpenQA.Selenium;
using Qa.TestFramework.Constants;

namespace Qa.TestFramework.Ui.Components;

public sealed class SearchBarComponent : BasePage
{
    public SearchBarComponent(IWebDriver driver, TimeSpan defaultTimeout)
        : base(driver, defaultTimeout)
    {
    }

    public IWebElement Input => FindByTestId(TestIds.SearchInput);
}
