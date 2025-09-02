using Allure.Net.Commons;
using AutomationFramework.Helpers;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace AutomationFramework.DriverManager
{
    public enum BrowserTypeEnum
    {
        Chromium,
        Firefox,
        Edge
    }

    public class DriverManager
    {
        private static IPlaywright? _playwright;
        private static IBrowser? _browser;
        private static IBrowserContext? _context;

        private static string? Browser = ConfigHelper.GetAppSetting("Browser"); // Get Browser type from App.config

        public static async Task<IBrowserContext> GetBrowserContextAsync()
        {
            if (_browser == null)
            {
                _playwright = await Playwright.CreateAsync();

                var browserOptions = new BrowserTypeLaunchOptions
                {
                    Headless = false,
                    Args = new[] { "--start-maximized" }
                };

                switch (Browser)
                {
                    case nameof(BrowserTypeEnum.Chromium):
                        _browser = await SetChromeBrowserProfileAsync();
                        break;
                    case nameof(BrowserTypeEnum.Firefox):
                        _browser = await SetFirefoxBrowserProfileAsync();
                        break;
                    case nameof(BrowserTypeEnum.Edge):
                        var edgePath = "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge";
                        browserOptions.ExecutablePath = edgePath;
                        _browser = await _playwright.Chromium.LaunchAsync(browserOptions);
                        break;
                    default:
                        throw new ArgumentException($"Unsupported browser type: {Browser}");
                }
            }
            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                RecordVideoDir = Path.Combine(AppContext.BaseDirectory, ConfigHelper.GetAppSetting("TempVideoDir")),
            });

            return _context;
        }

        public static async Task<IBrowser> SetChromeBrowserProfileAsync()
        {
            var browserOptions = new BrowserTypeLaunchOptions
            {
                Headless = false, // Set to false if you want to see the browser UI
                Args = new[] { "--start-maximized" },
            };

            return await _playwright!.Chromium.LaunchAsync(browserOptions);
        }

        public static async Task<IBrowser> SetFirefoxBrowserProfileAsync()
        {
            var browserOptions = new BrowserTypeLaunchOptions
            {
                Headless = false,
                Args = new[] { "--start-maximized" }
            };

            return await _playwright!.Firefox.LaunchAsync(browserOptions);
        }

        public static async Task CloseBrowserAsync()
        {
            if (_context != null)
            {
                await _context.CloseAsync();
                _context = null;
            }
            if (_browser != null)
            {
                await _browser.CloseAsync();
                _browser = null;
            }
            _playwright?.Dispose();
        }
    }
}