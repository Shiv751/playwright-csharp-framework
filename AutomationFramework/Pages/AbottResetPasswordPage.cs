using Allure.Net.Commons;
using AutomationFramework.Base;
using AutomationFramework.Helpers;
using AutomationFramework.Utils;
using Microsoft.Playwright;

namespace AutomationFramework.Pages;

public class AbottResetPasswordPage(IPage page) : BasePage(page)
{

    /* 
    The line `private readonly string url = Parser.GetProperty(ConfigHelper.GetAppSetting("URL"));` is
    initializing a private readonly string variable named `url` with the value retrieved from the
    configuration settings using the `ConfigHelper.GetAppSetting("URL")` method. The
    `ConfigHelper.GetAppSetting("URL")` method is used to fetch the value of the "URL" setting from the
    application configuration file. The `Parser.GetProperty()` method is then used to parse and retrieve
    the actual value associated with the "URL" setting. This URL value is typically used to navigate to
    a specific page or endpoint within the application during test automation. 
    */
    private readonly string url = Parser.GetProperty(ConfigHelper.GetAppSetting("URL"));

    // Locators (expression-bodied properties)
    private ILocator userName => page.GetByPlaceholder("Username");
    private ILocator password => page.GetByPlaceholder("Password");
    private ILocator signInButton => page.GetByRole(AriaRole.Button, new() { Name = "Sign In" });

    // Actions
    public async Task NavigateToResetPassword()
    {
        await AllureApi.Step("Navigate to Reset Password", async () =>
        {
            await page.GotoAsync(url);
        });
    }

    public async Task FillUsernameAndPasswordField(string _username, string _userPassword)
    {
        await AllureApi.Step("Fill UserName and Password", async () =>
        {
            await Fill(userName, _username);
            await Fill(password, _userPassword);
            await Click(signInButton);
        });

    }
}
