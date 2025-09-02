using System;
using System.Diagnostics;
using System.IO;
using AutomationFramework.Helpers;

namespace AutomationFramework
{
    class Program
    {
        private static readonly string AllureResultsDir = Path.Combine(AppContext.BaseDirectory, "allure-results");

        static void Main(string[] args)
        {
            try
            {
                DeleteAllTestReports();

                RunDotnetCleanAndBuild();

                RunDotnetTest(args: args.Length > 0 ? string.Join(" ", args) : string.Empty);

                RunGenerateAllureReport();

                RunServeAllureReport();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Environment.Exit(1);
            }
        }

        static void DeleteAllTestReports()
        {
            if (Directory.Exists(AllureResultsDir) && ConfigHelper.GetAppSetting("DeleteAllReports")?.ToLower() == "true")
            {
                try
                {
                    Directory.Delete(AllureResultsDir, true);
                    Console.WriteLine("Allure results directory deleted successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to delete Allure results directory: " + ex.Message);
                }
            }
        }
        static void RunServeAllureReport()
        {
            if (ConfigHelper.GetAppSetting("LaunchReport")?.ToLower() == "true")
            {
                RunAllureCommand($"serve \"{AllureResultsDir}\"");
            }
            else
            {
                Console.WriteLine("Skipping Allure report serving as per configuration.");
            }
        }
        static void RunGenerateAllureReport()
        {
            if (ConfigHelper.GetAppSetting("LaunchReport")?.ToLower() != "true")
                RunAllureCommand($"generate \"{AllureResultsDir}\" -o TestReport --clean");
        }
        static void RunDotnetTest(string args)
        {
            if (!RunDotnetCommand($"test -v m {args}"))
                Console.WriteLine("Tests failed.");
        }
        static void RunDotnetCleanAndBuild()
        {
            if (!RunDotnetClean() || !RunDotnetBuild())
                Environment.Exit(1);
        }
        static bool RunDotnetClean()
        {
            return RunProcess("dotnet", "clean");
        }
        static bool RunDotnetBuild()
        {
            return RunProcess("dotnet", "build");
        }
        static bool RunDotnetCommand(string arguments)
        {
            return RunProcess("dotnet", arguments);
        }

        static void RunAllureCommand(string arguments)
        {
            RunProcess("allure", arguments, waitForExit: true);
        }

        static bool RunProcess(string processName, string arguments, bool waitForExit = true)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = processName,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (var process = Process.Start(psi))
                {
                    if (process == null)
                        throw new Exception($"Failed to start process: {processName}");

                    if (waitForExit)
                    {
                        process.OutputDataReceived += (s, e) => { if (e.Data != null) Console.WriteLine(e.Data); };
                        process.ErrorDataReceived += (s, e) => { if (e.Data != null) Console.Error.WriteLine(e.Data); };
                        process.BeginOutputReadLine();
                        process.BeginErrorReadLine();
                        process.WaitForExit();
                        return process.ExitCode == 0;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to run '{processName} {arguments}': {ex.Message}");
                return false;
            }
        }
    }
}
