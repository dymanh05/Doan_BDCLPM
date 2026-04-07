using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Doan_BDCLPM.Pages
{
    /// <summary>
    /// Trang quản lý sản phẩm của Admin — /Admin/SanPhams
    /// Bảng: Tên sản phẩm | Tên loại hàng | Tên nhà cung cấp | Giá bán | Số lượng | Mô tả | Ảnh bìa
    /// Chức năng: Xem danh sách, Tạo mới, Xem chi tiết
    /// </summary>
    public class AdminProductPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private const string BASE_URL = "https://localhost:44373";
        public const string PRODUCT_LIST_URL = BASE_URL + "/Admin/SanPhams";
        public const string PRODUCT_CREATE_URL = BASE_URL + "/Admin/SanPhams/Create";

        // Bảng danh sách sản phẩm
        private By tableProducts = By.CssSelector("table");
        private By rowProducts = By.CssSelector("table tbody tr");

        // Nút "Tạo sản phẩm"
        private By linkTaoSanPham = By.XPath("//*[contains(text(),'Tạo sản phẩm') or contains(text(),'Create')]");

        // Nút "Xem" chi tiết
        private By linkXem = By.XPath("//a[contains(text(),'Xem') or contains(@class,'btn-primary')]");

        // Form tạo sản phẩm
        private By inputTenSP = By.Name("TenSP");
        private By inputGiaBan = By.Name("GiaBan");
        private By inputSoLuong = By.Name("SoLuong");
        private By inputMoTa = By.Name("MoTa");
        private By ddlLoaiHang = By.Name("MaLoai");
        private By ddlNhaCungCap = By.Name("MaNCC");
        private By btnSubmit = By.CssSelector("input[type='submit'], button[type='submit']");

        // Cột tiêu đề bảng
        private By headerTenSP = By.XPath("//th[contains(text(),'Tên sản phẩm')]");

        private IJavaScriptExecutor js => (IJavaScriptExecutor)driver;

        public AdminProductPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        // ── Navigate ──────────────────────────────────────────────────────
        public void GoToProductList()
        {
            driver.Navigate().GoToUrl(PRODUCT_LIST_URL);
            wait.Until(d =>
                d.FindElements(tableProducts).Count > 0 ||
                d.Url.ToLower().Contains("dangnhap") ||
                d.Url == BASE_URL + "/" ||
                d.Url == BASE_URL);
        }

        public void GoToCreateProduct()
        {
            driver.Navigate().GoToUrl(PRODUCT_CREATE_URL);
            Thread.Sleep(1500);
        }

        // ── Kiểm tra trạng thái trang ────────────────────────────────────
        public bool IsPageLoaded()
        {
            return driver.Url.ToLower().Contains("/admin/sanphams") &&
                   !driver.Url.ToLower().Contains("dangnhap");
        }

        public bool IsRedirectToLogin()
        {
            return driver.Url.ToLower().Contains("dangnhap");
        }

        public bool IsRedirectToHome()
        {
            var url = driver.Url.TrimEnd('/');
            return url == BASE_URL || url == BASE_URL + "/index" ||
                   (!driver.Url.ToLower().Contains("admin") &&
                    !driver.Url.ToLower().Contains("dangnhap"));
        }

        // ── Bảng sản phẩm ────────────────────────────────────────────────
        public bool HasTable()
        {
            return driver.FindElements(tableProducts).Count > 0;
        }

        public int GetProductCount()
        {
            return driver.FindElements(rowProducts).Count;
        }

        public bool HasProducts()
        {
            return GetProductCount() > 0;
        }

        public bool HasHeaderTenSanPham()
        {
            return driver.PageSource.Contains("Tên sản phẩm");
        }

        public bool HasHeaderGiaBan()
        {
            return driver.PageSource.Contains("Giá bán");
        }

        public bool HasHeaderSoLuong()
        {
            return driver.PageSource.Contains("Số lượng");
        }

        public bool HasHeaderLoaiHang()
        {
            return driver.PageSource.Contains("Tên loại hàng") ||
                   driver.PageSource.Contains("Loại hàng");
        }

        public bool HasHeaderNhaCungCap()
        {
            return driver.PageSource.Contains("Tên nhà cung cấp") ||
                   driver.PageSource.Contains("Nhà cung cấp");
        }

        public bool HasVND()
        {
            return driver.PageSource.Contains("VNĐ") ||
                   driver.PageSource.Contains("VND");
        }

        // ── Nút Tạo sản phẩm ─────────────────────────────────────────────
        public bool HasLinkTaoSanPham()
        {
            return driver.FindElements(linkTaoSanPham).Count > 0 ||
                   driver.PageSource.Contains("Tạo sản phẩm");
        }

        public void ClickTaoSanPham()
        {
            var link = wait.Until(ExpectedConditions.ElementToBeClickable(linkTaoSanPham));
            js.ExecuteScript("arguments[0].click();", link);
            Thread.Sleep(1000);
        }

        // ── Nút Xem chi tiết ─────────────────────────────────────────────
        public bool HasNutXem()
        {
            return driver.FindElements(linkXem).Count > 0 ||
                   driver.FindElements(By.CssSelector("a[href*='SanPhams']")).Count > 0;
        }

        public void ClickXemDauTien()
        {
            var links = driver.FindElements(linkXem);
            if (links.Count == 0)
                throw new Exception("Không tìm thấy nút Xem");
            js.ExecuteScript("arguments[0].scrollIntoView(true);", links[0]);
            Thread.Sleep(300);
            js.ExecuteScript("arguments[0].click();", links[0]);
            Thread.Sleep(1500);
        }

        // ── Tên sản phẩm đầu tiên ────────────────────────────────────────
        public string GetTenSanPhamDauTien()
        {
            try
            {
                var rows = driver.FindElements(rowProducts);
                if (rows.Count == 0) return string.Empty;
                var cells = rows[0].FindElements(By.TagName("td"));
                return cells.Count > 0 ? cells[0].Text.Trim() : string.Empty;
            }
            catch { return string.Empty; }
        }

        // ── Form tạo sản phẩm ────────────────────────────────────────────
        public bool IsCreatePageLoaded()
        {
            return driver.Url.ToLower().Contains("create") ||
                   driver.FindElements(inputTenSP).Count > 0;
        }
    }
}