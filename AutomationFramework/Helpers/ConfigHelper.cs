using System.Configuration;

namespace AutomationFramework.Helpers
{
    /// <summary>
    /// The `ConfigHelper` class provides utility methods for configuration settings and capturing screenshots.
    /// </summary>
    public static class ConfigHelper
    {
        /// <summary>
        /// The GetAppSetting method retrieves the value of a specified key from the application configuration settings.
        /// </summary>
        /// <param name="key">The key of the configuration setting.</param>
        /// <returns>Returns the value of the specified configuration setting.</returns>
        public static string GetAppSetting(string key) // GetAppSetting("Browser123") => "Chromium"
        {
            if (ConfigurationManager.AppSettings.AllKeys.Contains(key) == false)
            {
                throw new Exception(key + " not found in App.config");
            }
            else
            {
                return ConfigurationManager.AppSettings[key]!;
            }
        }
    }
}