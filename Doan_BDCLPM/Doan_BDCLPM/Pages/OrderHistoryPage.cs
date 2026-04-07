using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Doan_BDCLPM.Pages
{
    /// <summary>
    /// Trang lịch sử đơn hàng — /Donhangs
    /// Bảng gồm: Họ tên | Ngày đặt | Tình trạng | Thanh toán | Tổng tiền | Địa chỉ | Chi tiết
    /// </summary>
    public class OrderHistoryPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private const string HISTORY_URL = "https://localhost:44373/Donhangs";

        // Bảng danh sách đơn hàng
        private By tableOrders = By.CssSelector("table");
        // Từng dòng đơn hàng
        private By rowOrders = By.CssSelector("table tbody tr");
        // Nút Chi tiết: <a href="/Donhangs/Details/1" style="color:white;">Chi tiết</a>
        private By linkChiTiet = By.CssSelector("a[href*='/Donhangs/Details/']");
        // Cột Tình trạng
        private By colTinhTrang = By.XPath("//td[contains(text(),'xác nhận') or contains(text(),'Đã xác nhận') or contains(text(),'Đang chờ')]");
        // Cột Thanh toán
        private By colThanhToan = By.XPath("//td[contains(text(),'tiền mặt') or contains(text(),'chuyển khoản')]");
        // Cột Tổng tiền
        private By colTongTien = By.XPath("//td[contains(text(),'VNĐ') or contains(text(),'VND')]");

        private IJavaScriptExecutor js => (IJavaScriptExecutor)driver;

        public OrderHistoryPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void GoToUserHistory()
        {
            driver.Navigate().GoToUrl(HISTORY_URL);
            wait.Until(d =>
                d.FindElements(tableOrders).Count > 0 ||
                d.Url.ToLower().Contains("dangnhap"));
        }

        public bool IsPageLoaded()
        {
            return driver.Url.ToLower().Contains("donhangs") &&
                   !driver.Url.ToLower().Contains("dangnhap");
        }

        public bool IsRedirectToLogin()
        {
            return driver.Url.ToLower().Contains("dangnhap");
        }

        public bool HasOrders()
        {
            return driver.FindElements(rowOrders).Count > 0;
        }

        public int GetOrderCount()
        {
            return driver.FindElements(rowOrders).Count;
        }

        // Kiểm tra bảng có cột Tình trạng đơn hàng
        public bool HasCotTinhTrang()
        {
            return driver.FindElements(colTinhTrang).Count > 0 ||
                   driver.PageSource.Contains("xác nhận") ||
                   driver.PageSource.Contains("Tình trạng");
        }

        // Kiểm tra bảng có cột Thanh toán
        public bool HasCotThanhToan()
        {
            return driver.FindElements(colThanhToan).Count > 0 ||
                   driver.PageSource.Contains("tiền mặt") ||
                   driver.PageSource.Contains("Thanh toán");
        }

        // Kiểm tra bảng có cột Tổng tiền (VNĐ)
        public bool HasCotTongTien()
        {
            return driver.FindElements(colTongTien).Count > 0 ||
                   driver.PageSource.Contains("VNĐ") ||
                   driver.PageSource.Contains("Tổng tiền");
        }

        // Kiểm tra có hiển thị Tình trạng "Đang chờ xác nhận"
        public bool HasDangChoXacNhan()
        {
            return driver.PageSource.Contains("Đang chờ xác nhận") ||
                   driver.PageSource.Contains("chờ xác nhận");
        }

        // Kiểm tra có hiển thị Tình trạng "Đã xác nhận"
        public bool HasDaXacNhan()
        {
            return driver.PageSource.Contains("Đã xác nhận");
        }

        // Kiểm tra có hiển thị phương thức Thanh toán tiền mặt
        public bool HasThanhToanTienMat()
        {
            return driver.PageSource.Contains("tiền mặt") ||
                   driver.PageSource.Contains("Tiền mặt");
        }

        // Click nút Chi tiết của đơn hàng đầu tiên
        public void ClickChiTietDonHangDauTien()
        {
            var links = driver.FindElements(linkChiTiet);
            if (links.Count == 0)
                throw new Exception("Không tìm thấy nút Chi tiết nào");
            js.ExecuteScript("arguments[0].scrollIntoView(true);", links[0]);
            Thread.Sleep(300);
            js.ExecuteScript("arguments[0].click();", links[0]);
        }

        // Lấy số lượng nút Chi tiết
        public int GetChiTietCount()
        {
            return driver.FindElements(linkChiTiet).Count;
        }
    }
}