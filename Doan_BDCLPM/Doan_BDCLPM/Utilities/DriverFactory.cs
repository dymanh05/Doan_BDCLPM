using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace Doan_BDCLPM.Utilities
{
    public static class DriverFactory
    {
        // Lưu instance hiện tại để QuitDriver() không cần tham số cũng dùng được
        private static IWebDriver? _currentDriver;

        // ── Tạo driver mới ────────────────────────────────────────────────────
        public static IWebDriver CreateDriver()
        {
            var options = new ChromeOptions();
            // options.AddArgument("--headless");

            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-extensions");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--ignore-certificate-errors");
            options.AcceptInsecureCertificates = true;

            _currentDriver = new ChromeDriver(options);
            _currentDriver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            _currentDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            return _currentDriver;
        }

        // Alias: tương thích code cũ gọi DriverFactory.GetDriver()
        public static IWebDriver GetDriver() => CreateDriver();

        // ── Overload 1: KHÔNG truyền tham số (tương thích code cũ) ───────────
        public static void QuitDriver()
        {
            QuitDriver(_currentDriver);
            _currentDriver = null;
        }

        // ── Overload 2: TRUYỀN driver vào (cách mới) ─────────────────────────
        public static void QuitDriver(IWebDriver? driver)
        {
            try { driver?.Quit(); } catch { }
            try { driver?.Dispose(); } catch { }
            if (ReferenceEquals(driver, _currentDriver))
                _currentDriver = null;
        }
    }
}