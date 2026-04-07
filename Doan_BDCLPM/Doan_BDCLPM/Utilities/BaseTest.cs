using AventStack.ExtentReports;
using NUnit.Framework;
using OpenQA.Selenium;
using System;

namespace Doan_BDCLPM.Utilities
{
    [TestFixture]
    public class BaseTest : IDisposable
    {
        protected IWebDriver driver = null!;
        protected ExtentTest test = null!;
        private bool _disposed = false;

        [SetUp]
        public void SetUp()
        {
            _disposed = false;
            driver = DriverFactory.CreateDriver();
        }

        [TearDown]
        public void TearDown()
        {
            // Chụp ảnh khi test fail
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status
                        == NUnit.Framework.Interfaces.TestStatus.Failed)
                {
                    var shot = ((ITakesScreenshot)driver).GetScreenshot();
                    var path = $"fail_{TestContext.CurrentContext.Test.Name}_{DateTime.Now:HHmmss}.png";
                    shot.SaveAsFile(path);
                    TestContext.AddTestAttachment(path, "Failure screenshot");
                }
            }
            catch { }

            Dispose();
            TestReporter.Flush();
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                // Gọi overload KHÔNG tham số — luôn hoạt động dù code cũ hay mới
                DriverFactory.QuitDriver();
                _disposed = true;
            }
        }
    }
}