using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Doan_BDCLPM.Pages
{
    /// <summary>
    /// Trang chi tiết đơn hàng — /Donhangs/Details/{id}
    /// Bảng: Sản phẩm | Số lượng | Đơn giá / 1 sản phẩm | Thành tiền
    /// Nút: "Trở về"
    /// </summary>
    public class OrderDetailPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private const string BASE_URL = "https://localhost:44373";

        // Bảng chi tiết sản phẩm trong đơn
        private By tableSanPham = By.CssSelector("table");
        private By rowSanPham = By.CssSelector("table tbody tr");

        // Nút "Trở về"
        // <button class="btn"><a href="/Donhangs">Trở về</a></button> hoặc
        // <a href="/Donhangs">Trở về</a>
        private By btnTroVe = By.XPath("//*[contains(text(),'Trở về')]");
        private By linkTroVe = By.CssSelector("a[href*='Donhangs']:not([href*='Details'])");

        // Cột tiêu đề bảng
        private By headerSanPham = By.XPath("//th[contains(text(),'Sản phẩm')]");
        private By headerSoLuong = By.XPath("//th[contains(text(),'Số lượng')]");
        private By headerDonGia = By.XPath("//th[contains(text(),'Đơn giá')]");
        private By headerThanhTien = By.XPath("//th[contains(text(),'Thành tiền')]");

        private IJavaScriptExecutor js => (IJavaScriptExecutor)driver;

        public OrderDetailPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void GoTo(int orderId)
        {
            driver.Navigate().GoToUrl($"{BASE_URL}/Donhangs/Details/{orderId}");
            wait.Until(d => d.Url.ToLower().Contains("details") ||
                            d.Url.ToLower().Contains("dangnhap"));
        }

        public bool IsPageLoaded()
        {
            return driver.Url.ToLower().Contains("donhangs") &&
                   driver.Url.ToLower().Contains("details");
        }

        public bool IsRedirectToLogin()
        {
            return driver.Url.ToLower().Contains("dangnhap");
        }

        // Kiểm tra có bảng sản phẩm
        public bool HasBangSanPham()
        {
            return driver.FindElements(tableSanPham).Count > 0;
        }

        // Số dòng sản phẩm trong bảng
        public int GetSoLuongSanPham()
        {
            return driver.FindElements(rowSanPham).Count;
        }

        // Kiểm tra bảng có đủ 4 cột: Sản phẩm, Số lượng, Đơn giá, Thành tiền
        public bool HasDuCotBang()
        {
            string src = driver.PageSource;
            return src.Contains("Sản phẩm") &&
                   src.Contains("Số lượng") &&
                   (src.Contains("Đơn giá") || src.Contains("đơn giá")) &&
                   (src.Contains("Thành tiền") || src.Contains("thành tiền"));
        }

        // Kiểm tra có hiển thị VNĐ (giá tiền)
        public bool HasGiaTien()
        {
            return driver.PageSource.Contains("VNĐ") ||
                   driver.PageSource.Contains("VND");
        }

        // Kiểm tra có nút "Trở về"
        public bool HasNutTroVe()
        {
            return driver.FindElements(btnTroVe).Count > 0 ||
                   driver.PageSource.Contains("Trở về");
        }

        // Click nút "Trở về" → về trang /Donhangs
        public void ClickTroVe()
        {
            var btn = wait.Until(ExpectedConditions.ElementToBeClickable(btnTroVe));
            js.ExecuteScript("arguments[0].scrollIntoView(true);", btn);
            Thread.Sleep(300);
            js.ExecuteScript("arguments[0].click();", btn);
        }

        // Lấy tên sản phẩm đầu tiên trong bảng
        public string GetTenSanPhamDauTien()
        {
            try
            {
                var rows = driver.FindElements(rowSanPham);
                if (rows.Count == 0) return string.Empty;
                var cells = rows[0].FindElements(By.TagName("td"));
                return cells.Count > 0 ? cells[0].Text.Trim() : string.Empty;
            }
            catch { return string.Empty; }
        }

        // Lấy thành tiền của dòng đầu tiên
        public string GetThanhTienDauTien()
        {
            try
            {
                var rows = driver.FindElements(rowSanPham);
                if (rows.Count == 0) return string.Empty;
                var cells = rows[0].FindElements(By.TagName("td"));
                return cells.Count >= 4 ? cells[3].Text.Trim() : string.Empty;
            }
            catch { return string.Empty; }
        }
    }
}