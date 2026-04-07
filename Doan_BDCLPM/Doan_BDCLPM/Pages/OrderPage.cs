using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Doan_BDCLPM.Pages
{
    public class OrderPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private const string BASE_URL = "https://localhost:44373";
        private const string PRODUCT_URL = BASE_URL + "/";
        private const string CART_URL = BASE_URL + "/GioHang/GioHang";
        private const string CHECKOUT_URL = BASE_URL + "/GioHang/ThanhToanDonHang";
        // ✅ URL đăng xuất đúng
        public const string LOGOUT_URL = BASE_URL + "/User/DangXuat";

        private By btnThemVaoGio = By.Id("bgnGioHang");
        private By btnDatHangTaiGio = By.CssSelector("input[type='submit'][value='Đặt hàng']");
        private By txtDiaChi = By.Name("DiaChiNhanHang");
        private By ddlPhuongThuc = By.Name("MaTT");
        private By btnDatHangNgay = By.CssSelector("input[type='submit'][value='Đặt hàng ngay']");
        private By lblError = By.CssSelector(
            ".text-danger, .field-validation-error, " +
            ".validation-summary-errors, .alert-danger");

        private IJavaScriptExecutor js => (IJavaScriptExecutor)driver;

        public OrderPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        // ── Đăng xuất ────────────────────────────────────────────────────────
        public void DangXuat()
        {
            driver.Navigate().GoToUrl(LOGOUT_URL);
            // Chờ về trang chủ sau khi đăng xuất
            wait.Until(d => d.Url == BASE_URL + "/" || d.Url == BASE_URL);
            Thread.Sleep(500);
        }

        // ── BƯỚC 1: Thêm sản phẩm vào giỏ ──────────────────────────────────
        public void ThemSanPhamVaoGio()
        {
            driver.Navigate().GoToUrl(PRODUCT_URL);
            var btn = wait.Until(ExpectedConditions.ElementToBeClickable(btnThemVaoGio));
            js.ExecuteScript("arguments[0].scrollIntoView(true);", btn);
            Thread.Sleep(300);
            js.ExecuteScript("arguments[0].click();", btn);
            Thread.Sleep(1500);
        }

        // ── BƯỚC 2: Mở giỏ hàng ─────────────────────────────────────────────
        public void MoGioHang()
        {
            driver.Navigate().GoToUrl(CART_URL);
            wait.Until(ExpectedConditions.ElementIsVisible(btnDatHangTaiGio));
        }

        // ── BƯỚC 3: Nhấn Đặt hàng → sang trang thanh toán ──────────────────
        public void NhanDatHangTaiGio()
        {
            var btn = wait.Until(ExpectedConditions.ElementToBeClickable(btnDatHangTaiGio));
            js.ExecuteScript("arguments[0].scrollIntoView(true);", btn);
            Thread.Sleep(300);
            js.ExecuteScript("arguments[0].click();", btn);
            Thread.Sleep(1000);
            driver.Navigate().GoToUrl(CHECKOUT_URL);
            wait.Until(ExpectedConditions.ElementIsVisible(txtDiaChi));
        }

        // ── BƯỚC 4: Nhập thông tin và xác nhận ──────────────────────────────
        public void NhapThongTinVaXacNhan(string diaChi, string maTT = "1")
        {
            var field = wait.Until(ExpectedConditions.ElementIsVisible(txtDiaChi));
            field.Clear();
            if (!string.IsNullOrEmpty(diaChi))
                field.SendKeys(diaChi);

            try
            {
                new SelectElement(driver.FindElement(ddlPhuongThuc))
                    .SelectByValue(maTT);
            }
            catch { }

            var submitBtn = wait.Until(ExpectedConditions.ElementToBeClickable(btnDatHangNgay));
            js.ExecuteScript("arguments[0].scrollIntoView(true);", submitBtn);
            Thread.Sleep(300);
            js.ExecuteScript("arguments[0].click();", submitBtn);
        }

        // ── Kiểm tra kết quả ─────────────────────────────────────────────────
        public bool IsDatHangThanhCong()
        {
            try { return wait.Until(d => UrlLaDonHangs(d.Url)); }
            catch { return false; }
        }

        private bool UrlLaDonHangs(string url)
        {
            var u = url.ToLower().TrimEnd('/');
            return u.EndsWith("/donhangs")
                || u.Contains("/donhangs/index")
                || u.Contains("/donhangs/details");
        }

        public bool IsHienThiLoi()
        {
            try
            {
                Thread.Sleep(1500);
                bool vanOThanhToan = driver.Url.ToLower().Contains("thanhtoanddonhang");
                bool coLoi = driver.FindElements(lblError).Count > 0;
                return vanOThanhToan || coLoi;
            }
            catch { return false; }
        }

        public bool IsRedirectToLogin()
        {
            try { return wait.Until(d => d.Url.ToLower().Contains("dangnhap")); }
            catch { return false; }
        }

        public void VeTrangChu() => driver.Navigate().GoToUrl(BASE_URL);
    }
}