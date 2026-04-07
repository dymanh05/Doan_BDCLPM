using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Doan_BDCLPM.Pages
{
    /// <summary>
    /// Trang quản lý đơn hàng của Admin — /Admin/Donhangs
    /// Lưu ý: Chức năng này hiện tại redirect về trang Home (bug/chưa implement)
    /// </summary>
    public class AdminOrderPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private const string BASE_URL = "https://localhost:44373";
        public const string ADMIN_ORDER_URL = BASE_URL + "/Admin/Donhangs";
        public const string ADMIN_DASHBOARD_URL = BASE_URL + "/Admin";

        // Bảng đơn hàng (nếu trang load được)
        private By tableOrders = By.CssSelector("table");
        private By rowOrders = By.CssSelector("table tbody tr");

        // Menu "Đơn hàng" trong admin sidebar
        private By menuDonHang = By.XPath("//a[contains(text(),'Đơn hàng')]");

        private IJavaScriptExecutor js => (IJavaScriptExecutor)driver;

        public AdminOrderPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        // ── Navigate ──────────────────────────────────────────────────────
        public void GoToAdminOrderPage()
        {
            driver.Navigate().GoToUrl(ADMIN_ORDER_URL);
            Thread.Sleep(2000);
        }

        public void GoToAdminDashboard()
        {
            driver.Navigate().GoToUrl(ADMIN_DASHBOARD_URL);
            Thread.Sleep(1500);
        }

        public void ClickMenuDonHang()
        {
            try
            {
                var menu = wait.Until(ExpectedConditions.ElementToBeClickable(menuDonHang));
                js.ExecuteScript("arguments[0].click();", menu);
                Thread.Sleep(2000);
            }
            catch { }
        }

        // ── Kiểm tra trạng thái trang ────────────────────────────────────
        public bool IsAdminOrderPageLoaded()
        {
            return driver.Url.ToLower().Contains("/admin/donhangs");
        }

        public bool IsRedirectToHome()
        {
            var url = driver.Url.TrimEnd('/');
            return url == BASE_URL ||
                   url == BASE_URL + "/index" ||
                   url == BASE_URL + "/home" ||
                   (!driver.Url.ToLower().Contains("admin/donhangs") &&
                    !driver.Url.ToLower().Contains("dangnhap"));
        }

        public bool IsRedirectToLogin()
        {
            return driver.Url.ToLower().Contains("dangnhap");
        }

        public bool IsRedirectToAdminDashboard()
        {
            return driver.Url.ToLower().Contains("/admin") &&
                   !driver.Url.ToLower().Contains("donhangs");
        }

        public bool IsAdminDashboardLoaded()
        {
            return driver.Url.ToLower().Contains("/admin") &&
                   !driver.Url.ToLower().Contains("dangnhap");
        }

        // ── Bảng đơn hàng (nếu trang load được) ─────────────────────────
        public bool HasTable()
        {
            return driver.FindElements(tableOrders).Count > 0;
        }

        public int GetOrderCount()
        {
            return driver.FindElements(rowOrders).Count;
        }

        // ── Menu Admin ───────────────────────────────────────────────────
        public bool HasMenuDonHang()
        {
            return driver.FindElements(menuDonHang).Count > 0 ||
                   driver.PageSource.Contains("Đơn hàng");
        }
    }
}