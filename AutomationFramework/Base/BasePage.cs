using Microsoft.Playwright;

namespace AutomationFramework.Base
{
    public class BasePage(IPage page)
    {
        protected IPage Page = page;

        public async Task WaitForPageLoad()
        {
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task WaitForElementToDisplay(ILocator selector, int timeout = 5000)
        {
            await selector.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = timeout });
        }

        public async Task WaitForElementToBeClickable(ILocator selector, int timeout = 5000)
        {
            await selector.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Attached, Timeout = timeout });
            var element = await selector.ElementHandleAsync();
            if (element != null)
            {
                await element.WaitForElementStateAsync(ElementState.Enabled, new() { Timeout = timeout });
            }
        }

        public async Task<IElementHandle?> FindElement(ILocator selector)
        {
            return await selector.ElementHandleAsync();
        }

        public async Task ScrollToView(ILocator selector)
        {
            var element = await FindElement(selector);
            if (element != null)
            {
                await element.ScrollIntoViewIfNeededAsync();
            }
        }

        public async Task Click(ILocator selector)
        {
            await WaitForElementToBeClickable(selector);
            await selector.ClickAsync();
        }

        public async Task SelectDropDownByValue(ILocator selector, string value)
        {
            await selector.SelectOptionAsync(new SelectOptionValue { Value = value });
        }

        public async Task MouseOver(ILocator selector)
        {
            await selector.HoverAsync();
        }

        public async Task NavigateToUrl(string url)
        {
            await Page.GotoAsync(url);
        }

        public async Task Fill(ILocator selector, string text, bool clear = true)
        {
            await WaitForElementToDisplay(selector);
            if (clear)
            {
                await selector.FillAsync("");
            }
            await selector.FillAsync(text.Trim());
        }

        public async Task<string?> GetText(ILocator selector)
        {
            var element = await FindElement(selector);
            return element != null ? await element.InnerTextAsync() : null;
        }

        public async Task ClickByLinkText(string linkText)
        {
            var element = await Page.QuerySelectorAsync($"a:text('{linkText}')");
            if (element != null)
            {
                await element.ClickAsync();
            }
        }

        public void SwitchToDefaultContent(IPage defaultPage)
        {
            Page = defaultPage;
        }

        public async Task SwitchTab(int tabIndex)
        {
            var context = Page.Context;
            var pages = context.Pages;
            if (tabIndex >= 0 && tabIndex < pages.Count)
            {
                Page = pages[tabIndex];
                await Page.BringToFrontAsync();
            }
        }

        public async Task SelectDropDownByText(ILocator selector, string text)
        {
            await selector.SelectOptionAsync(new SelectOptionValue { Label = text });
        }

        // public async Task SelectDropDownByIndex(ILocator selector, int index)
        // {
        //     var options = await selector.QuerySelectorAllAsync("option");
        //     if (index >= 0 && index < options.Count)
        //     {
        //         var value = await options[index].GetAttributeAsync("value");
        //         if (value != null)
        //         {
        //             await SelectDropDownByValue(selector, value);
        //         }
        //     }
        // }

        public async Task<bool> IsElementDisplayed(ILocator selector)
        {
            var element = await FindElement(selector);
            return element != null && await element.IsVisibleAsync();
        }

        public async Task<bool> IsElementEnabled(ILocator selector)
        {
            var element = await FindElement(selector);
            return element != null && await element.IsEnabledAsync();
        }

        public async Task<string?> GetElementAttribute(ILocator selector, string attribute)
        {
            var element = await FindElement(selector);
            return element != null ? await element.GetAttributeAsync(attribute) : null;
        }

        public async Task<string?> GetElementCssValue(ILocator selector, string property)
        {
            var element = await FindElement(selector);
            if (element != null)
            {
                return await element.EvaluateAsync<string>($"el => getComputedStyle(el).getPropertyValue('{property}')");
            }
            return null;
        }

        public async Task DoubleClick(ILocator selector)
        {
            await selector.DblClickAsync();
        }

        public async Task RightClick(ILocator selector)
        {
            await selector.ClickAsync(new() { Button = MouseButton.Right });
        }

        // public async Task DragAndDrop(ILocator sourceSelector, ILocator targetSelector)
        // {
        //     await sourceSelector.DragAndDropAsync(targetSelector);
        // }

        public static async Task Delay(int seconds)
        {
            await Task.Delay(seconds * 1000);
        }

        public async Task ClickByJavaScript(ILocator selector)
        {
            var element = await FindElement(selector);
            if (element != null)
            {
                await element.EvaluateAsync("el => el.click()");
            }
        }

        public async Task AcceptAlert()
        {
            var dialogTcs = new TaskCompletionSource<bool>();
            void Handler(object? sender, IDialog dialog)
            {
                dialog.AcceptAsync().ContinueWith(_ => dialogTcs.SetResult(true));
                Page.Dialog -= Handler;
            }
            Page.Dialog += Handler;
            await dialogTcs.Task;
        }

        public async Task DismissAlert()
        {
            var dialogTcs = new TaskCompletionSource<bool>();
            void Handler(object? sender, IDialog dialog)
            {
                dialog.DismissAsync().ContinueWith(_ => dialogTcs.SetResult(true));
                Page.Dialog -= Handler;
            }
            Page.Dialog += Handler;
            await dialogTcs.Task;
        }

        public async Task<string?> GetAlertText()
        {
            var tcs = new TaskCompletionSource<string?>();
            void Handler(object? sender, IDialog dialog)
            {
                tcs.SetResult(dialog.Message);
                dialog.DismissAsync();
                Page.Dialog -= Handler;
            }
            Page.Dialog += Handler;
            return await tcs.Task;
        }

        public async Task SendKeysToAlert(string text)
        {
            var dialogTcs = new TaskCompletionSource<bool>();
            void Handler(object? sender, IDialog dialog)
            {
                dialog.AcceptAsync(text).ContinueWith(_ => dialogTcs.SetResult(true));
                Page.Dialog -= Handler;
            }
            Page.Dialog += Handler;
            await dialogTcs.Task;
        }
        public async Task UploadFile(ILocator selector, string filePath)
        {
            await selector.SetInputFilesAsync(filePath);
        }

        public async Task Clear(ILocator selector)
        {
            await selector.FillAsync("");
        }

        public async Task PressKey(ILocator selector, string key)
        {
            await selector.PressAsync(key);
        }

        public async Task Type(ILocator selector, string text, int delay = 50)
        {
            await selector.TypeAsync(text, new LocatorTypeOptions { Delay = delay });
        }

        public async Task TakeScreenshot(string path)
        {
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = path });
        }

        public async Task ScrollToBottom()
        {
            await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        }

        public async Task ScrollToTop()
        {
            await Page.EvaluateAsync("window.scrollTo(0, 0)");
        }

        public async Task Focus(ILocator selector)
        {
            await selector.FocusAsync();
        }

        public async Task Blur(ILocator selector)
        {
            await selector.EvaluateAsync("el => el.blur()");
        }

        public async Task<string?> GetValue(ILocator selector)
        {
            return await selector.InputValueAsync();
        }

        public async Task Check(ILocator selector)
        {
            await selector.CheckAsync();
        }

        public async Task Uncheck(ILocator selector)
        {
            await selector.UncheckAsync();
        }

        public async Task Submit(ILocator selector)
        {
            await selector.EvaluateAsync("el => el.submit()");
        }

        public async Task<int> GetElementsCount(ILocator selector)
        {
            return await selector.CountAsync();
        }

        public async Task<string?> GetOuterHtml(ILocator selector)
        {
            var element = await FindElement(selector);
            return element != null ? await element.EvaluateAsync<string>("el => el.outerHTML") : null;
        }
    }
}
