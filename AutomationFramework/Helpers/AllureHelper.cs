using System.Globalization;
using Allure.Net.Commons;
using Microsoft.Playwright;


namespace AutomationFramework.Helpers
{
    public static class Utilities
    {
        private static string _browser = ConfigHelper.GetAppSetting("Browser");

        public static string GenerateFileName(string testName, string extension)
        {
            string browser = _browser;
            string os =
                OperatingSystem.IsLinux() ? "linux" :
                OperatingSystem.IsMacOS() ? "macos" :
                OperatingSystem.IsWindows() ? "windows" :
                "other";

            string utcNow = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd-HH-mm-ss", CultureInfo.InvariantCulture);
            return $"{testName}_{browser}_{os}_{utcNow}{extension}";
        }
    }

    public static class AllureHelper
    {
        public static async Task AttachScreenshotAndVideo(IPage page, IBrowserContext? context = null)

        {
            var screenshotBytes = await page.ScreenshotAsync(new PageScreenshotOptions { FullPage = false });
            var fileName = Utilities.GenerateFileName("img", ".png");
            var allureResultsDir = Path.Combine(AppContext.BaseDirectory, "allure-results");

            if (!Directory.Exists(allureResultsDir) && allureResultsDir != null)
                Directory.CreateDirectory(allureResultsDir);
            var filePath = Path.Combine(allureResultsDir, fileName);
            await File.WriteAllBytesAsync(filePath, screenshotBytes);
            try
            {
                AllureApi.AddAttachment("Screenshot", "image/png", filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to attach screenshot to Allure report: " + ex.Message);
            }
            finally
            {
                await page.CloseAsync();
            }

            await TryCaptureVideoAsync(page, context);
        }

        public static async Task TryCaptureVideoAsync(IPage page, IBrowserContext? context = null)
        {
            try
            {
                var fileName = Utilities.GenerateFileName("video", ".webm");
                string path = Path.Combine(AppContext.BaseDirectory, ConfigHelper.GetAppSetting("TempVideoDir"), fileName);

                if (page.Video != null)
                {
                    await page.Video.SaveAsAsync(path);
                    // Attach video to Allure report
                    AllureApi.AddAttachment("Video", "video/webm", path);
                }
                else
                {
                    Console.WriteLine("Video recording was not enabled for this page.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to capture video: " + ex);
            }
            finally
            {
                if (context != null)
                {
                    await context.CloseAsync();
                }
                // Delete video folder if it exists
                var videoDir = Path.Combine(AppContext.BaseDirectory, ConfigHelper.GetAppSetting("TempVideoDir"));
                if (Directory.Exists(videoDir) && ConfigHelper.GetAppSetting("DeleteAllOlderVideos")?.ToLower() == "true")
                {
                    try
                    {
                        Directory.Delete(videoDir, true);
                        Console.WriteLine("----------------------------------------------------------------------------------------------");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to delete video directory: " + ex.Message);
                    }
                }
            }
        }
    }
}

