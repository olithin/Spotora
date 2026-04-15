using OpenQA.Selenium;
using Qa.TestFramework.Constants;

namespace Qa.TestFramework.Ui.Pages;

public sealed class LoginPage : BasePage
{
    public LoginPage(IWebDriver driver, TimeSpan defaultTimeout)
        : base(driver, defaultTimeout)
    {
    }

    public void Navigate(string baseUrl)
    {
        var root = baseUrl.TrimEnd('/');
        Driver.Navigate().GoToUrl($"{root}/login");
    }

    public void SubmitLogin(string email, string password)
    {
        FindByTestId(TestIds.LoginEmail).Clear();
        FindByTestId(TestIds.LoginEmail).SendKeys(email);
        FindByTestId(TestIds.LoginPassword).Clear();
        FindByTestId(TestIds.LoginPassword).SendKeys(password);
        FindByTestId(TestIds.LoginSubmit).Click();
    }
}
