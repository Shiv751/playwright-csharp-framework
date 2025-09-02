using System.Threading.Tasks;
using AutomationFramework.Base;
using Microsoft.Playwright;

namespace AutomationFramework.Pages;

public class SearchPage : BasePage
{
    private readonly ILocator _searchTermInput;

    public SearchPage(IPage page) : base(page)
    {
        _searchTermInput = page.Locator("[inputmode=\"search\"]");
    }

    public async Task GotoAsync()
    {
        await Page.GotoAsync("https://bing.com");
    }

    public async Task SearchAsync(string text)
    {
        await Fill(_searchTermInput, text);
        await _searchTermInput.PressAsync("Enter");
    }
}