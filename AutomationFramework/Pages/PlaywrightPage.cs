using System.Threading.Tasks;
using AutomationFramework.Base;
using Microsoft.Playwright;

namespace AutomationFramework.Pages
{
    public class PlaywrightPage : BasePage
    {
        IPage Page;
        private const string PlaywrightUrl = "https://playwright.dev";

        // Interactive locators
        public ILocator GetStartedButton => Page.Locator("text=Get started");
        public ILocator SearchInput => Page.Locator("input[placeholder='Search']");
        public ILocator DocsMenu => Page.Locator("nav[role='navigation'] >> text=Docs");
        public ILocator GithubLink => Page.Locator("a[aria-label='GitHub repository']");

        public PlaywrightPage(IPage page) : base(page)
        {
            // Initialize the page with the provided Playwright page instance
            Page = page;
        }

        public async Task OpenAsync()
        {
            await NavigateToUrl(PlaywrightUrl);
            await WaitForPageLoad();
        }

        public async Task ClickGetStartedAsync()
        {
            await Click(GetStartedButton);
        }

        public async Task<bool> IsSearchInputDisplayedAsync()
        {
            return await IsElementDisplayed(SearchInput);
        }

        public async Task ClickDocsMenuAsync()
        {
            await Click(DocsMenu);
        }

        public async Task ClickGithubLinkAsync()
        {
            await Click(GithubLink);
        }
    }
}
