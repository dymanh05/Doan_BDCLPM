using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;

namespace Doan_BDCLPM.Utilities
{
    public static class TestReporter
    {
        private static ExtentReports _extent;
        private static readonly object _lock = new object();

        private static ExtentReports GetInstance()
        {
            lock (_lock)
            {
                if (_extent == null)
                {
                    var reportPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "TestReport",
                        $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.html"
                    );
                    Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

                    var htmlReporter = new ExtentSparkReporter(reportPath);
                    htmlReporter.Config.DocumentTitle = "Doan BDCLPM Test Report";
                    htmlReporter.Config.ReportName = "Automation Test Report";

                    _extent = new ExtentReports();
                    _extent.AttachReporter(htmlReporter);
                    _extent.AddSystemInfo("Environment", "localhost:44373");
                    _extent.AddSystemInfo("Browser", "Chrome");
                }
                return _extent;
            }
        }

        public static ExtentTest CreateTest(string testId, string description)
        {
            return GetInstance().CreateTest($"[{testId}] {description}");
        }

        public static void Flush()
        {
            _extent?.Flush();
        }
    }
}