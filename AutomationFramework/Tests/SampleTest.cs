using Xunit;
using AutomationFramework.Helpers;
using Allure.Xunit.Attributes;
using Allure.Net.Commons;
using AutomationFramework.Pages;
using AutomationFramework.Base;
using AutomationFramework.Utils;

namespace AutomationFramework.Tests
{
    // Behaviours
    [AllureOwner("Hashim")]
    [AllureParentSuite("All Tests Parent Suite")]
    //  [Parallelizable(false ? ParallelScope.Children : ParallelScope.None)]
    public class SampleTest : BaseTest
    {
        // [Fact(DisplayName = "Validate Playwright Home Page")]

        [AllureTag("TAG-1")]
        [AllureDescription("My long test description; Lorem ipsum dolor sit amet.")]
        [AllureSeverity(SeverityLevel.minor)]
        [AllureIssue("DPEQA-1987")]
        [Trait("Category", "Smoke")]
        [RetryFact(1, DisplayName = "Validate Playwright Home Page")]

        public async Task OpenHomePageTest()
        {
            var playwrightPage = new PlaywrightPage(_page);
            try
            {
                // Console.WriteLine(ConfigHelper.GetAppSetting("Environment")); // Example of using ConfigHelper
                // Console.WriteLine(Parser.GetProperty(ConfigHelper.GetAppSetting("URL"))); // Example of using Parser
                // Console.WriteLine(TestData.List("Default_Users")); // Example of using TestData
                // Console.WriteLine(TestData.GetTestData("resetPassword.email")); // Example of using TestData with split

                await AllureApi.Step("Navigate to https://playwright.dev", async () =>
                {
                    await playwrightPage.OpenAsync();
                    await Expect(_page).ToHaveURLAsync("https://playwfright.dev/");
                    // Assert.Contains("Playwright", await _page.TitleAsync());
                });

                // Assert.Contains("Playwright", await playwrightPage.TitleAsync());
            }
            catch
            {
                await AllureHelper.AttachScreenshotAndVideo(_page, _browserContext);
                throw;
            }
        }

        // [Collection("Our Test Collection #1")]
        [RetryFact(2, DisplayName = "Validate Big Ecommerce App Search Functionality")]

        public async Task BigEcommerceApp()
        {
            var searchPage = new SearchPage(_page);
            try
            {
                await searchPage.GotoAsync();
                await searchPage.SearchAsync("search query");
            }
            catch
            {
                await AllureHelper.AttachScreenshotAndVideo(_page, _browserContext);
                throw;
            }
        }
    }
}
