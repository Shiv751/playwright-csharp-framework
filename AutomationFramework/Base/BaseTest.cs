using AutomationFramework.Helpers;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Microsoft.VisualBasic;
using Xunit;

namespace AutomationFramework.Base
{

    public class BaseTest : PlaywrightTest, IAsyncLifetime
    {
        protected IBrowserContext _browserContext;
        protected IPage _page;

        public IBrowserContext GetBrowserContext() => _browserContext;
        public IPage GetPage() => _page;

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();
            SetDefaultExpectTimeout(5 * 1000);
            _browserContext = await DriverManager.DriverManager.GetBrowserContextAsync();
            _page = await _browserContext.NewPageAsync();
        }

        public override async Task DisposeAsync()
        {
            await _browserContext.CloseAsync();
            await base.DisposeAsync();
        }

        protected async Task<IPage> CreateNewPageAsync(IBrowserContext browserContext)
        {
            return await browserContext.NewPageAsync();
        }
        protected async Task<IBrowserContext> GetBrowserContextAsync()
        {
            return await DriverManager.DriverManager.GetBrowserContextAsync();
        }
        protected async Task CloseBrowserContextAsync(IBrowserContext browserContext)
        {
            await browserContext.CloseAsync();
        }
    }
}