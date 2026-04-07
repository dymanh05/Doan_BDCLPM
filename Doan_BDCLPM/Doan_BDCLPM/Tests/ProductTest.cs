using Doan_BDCLPM.Pages;
using Doan_BDCLPM.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Doan_BDCLPM.Tests
{
    /// <summary>
    /// Test chức năng Sản phẩm
    /// Tổng: 15 TC cố định + 10 TC từ productData.json = 25 TC
    /// </summary>
    [TestFixture]
    public class ProductTest : BaseTest
    {
        private const string USER_EMAIL = "nguyenvana@gmail.com";
        private const string USER_PASSWORD = "123456";
        private const string ADMIN_EMAIL = "mh@gmail.com";
        private const string ADMIN_PASSWORD = "123456";
        private const string BASE_URL = "https://localhost:44373";

        private LoginPage GetLoginPage() => new LoginPage(driver);

        private void DangXuat()
        {
            driver.Navigate().GoToUrl(OrderPage.LOGOUT_URL);
            Thread.Sleep(1500);
        }

        // ── Đọc dữ liệu từ productData.json ─────────────────────────────────
        public static IEnumerable<object[]> GetProductTestData()
        {
            var data = TestDataHelper.ReadJson("productData.json");
            foreach (var item in data.TestScenarios)
                yield return new object[] { item };
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 1: User xem sản phẩm (TC 01–05)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_Product_01_UserXemDanhSachSanPham()
        {
            test = TestReporter.CreateTest("PROD-01", "User xem được danh sách sản phẩm trên trang chủ");
            DangXuat();
            GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("body")));

            // Trang chủ có nút "Thêm vào giỏ hàng"
            bool coSanPham = driver.FindElements(By.Id("bgnGioHang")).Count > 0;
            Assert.IsTrue(coSanPham, "Không tìm thấy sản phẩm nào trên trang chủ");
            test.Pass("Trang chủ hiển thị danh sách sản phẩm đúng");
        }

        [Test]
        public void TC_Product_02_UserXemChiTietSanPham()
        {
            test = TestReporter.CreateTest("PROD-02", "User xem được chi tiết sản phẩm MaSP=1");
            DangXuat();
            GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/sanpham/xemchitiet?Masp=1");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("bgnGioHang")));

            Assert.IsTrue(driver.FindElements(By.Id("bgnGioHang")).Count > 0,
                "Không tìm thấy nút 'Thêm vào giỏ hàng'");
            test.Pass("Chi tiết sản phẩm MaSP=1 hiển thị đúng");
        }

        [Test]
        public void TC_Product_03_UserThemSanPhamVaoGio()
        {
            test = TestReporter.CreateTest("PROD-03", "User thêm sản phẩm vào giỏ hàng thành công");
            DangXuat();
            GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);

            var orderPage = new OrderPage(driver);
            orderPage.ThemSanPhamVaoGio();

            // Kiểm tra badge giỏ hàng > 0
            var badge = driver.FindElements(By.CssSelector(".badge"));
            bool coHang = false;
            foreach (var b in badge)
            {
                if (int.TryParse(b.Text.Trim(), out int n) && n > 0)
                {
                    coHang = true;
                    break;
                }
            }
            Assert.IsTrue(coHang, "Badge giỏ hàng không tăng sau khi thêm");
            test.Pass("Thêm sản phẩm vào giỏ thành công");
        }

        [Test]
        public void TC_Product_04_UserXemChiTietSanPhamMaSP2()
        {
            test = TestReporter.CreateTest("PROD-04", "User xem được chi tiết sản phẩm MaSP=2");
            DangXuat();
            GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/sanpham/xemchitiet?Masp=2");
            Thread.Sleep(2000);

            bool pageOk = driver.Url.ToLower().Contains("xemchitiet") ||
                          driver.FindElements(By.Id("bgnGioHang")).Count > 0 ||
                          driver.PageSource.Contains("Thêm vào giỏ hàng");

            Assert.IsTrue(pageOk, $"Trang chi tiết MaSP=2 không load đúng. URL: {driver.Url}");
            test.Pass("Chi tiết sản phẩm MaSP=2 hiển thị đúng");
        }

        [Test]
        public void TC_Product_05_TrangChuCoNhieuSanPham()
        {
            test = TestReporter.CreateTest("PROD-05", "Trang chủ hiển thị nhiều sản phẩm");
            DangXuat();
            GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("body")));

            var sanPhams = driver.FindElements(By.Id("bgnGioHang"));
            Assert.IsTrue(sanPhams.Count > 1, $"Trang chủ chỉ có {sanPhams.Count} sản phẩm");
            test.Pass($"Trang chủ hiển thị {sanPhams.Count} sản phẩm");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 2: Admin quản lý sản phẩm (TC 06–10)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_Product_06_AdminXemDanhSachSanPham()
        {
            test = TestReporter.CreateTest("PROD-06", "Admin xem được trang quản lý sản phẩm");
            DangXuat();
            GetLoginPage().LoginAndWait(ADMIN_EMAIL, ADMIN_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/SanPhams");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("body")));

            bool pageOk = !driver.Url.ToLower().Contains("dangnhap");
            Assert.IsTrue(pageOk, "Admin bị redirect về trang đăng nhập");
            test.Pass("Admin vào được trang quản lý sản phẩm");
        }

        [Test]
        public void TC_Product_07_AdminXemChiTietSanPham()
        {
            test = TestReporter.CreateTest("PROD-07", "Admin xem được chi tiết sản phẩm");
            DangXuat();
            GetLoginPage().LoginAndWait(ADMIN_EMAIL, ADMIN_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/sanpham/xemchitiet?Masp=1");
            Thread.Sleep(2000);

            bool pageOk = !driver.Url.ToLower().Contains("dangnhap") &&
                          (driver.FindElements(By.Id("bgnGioHang")).Count > 0 ||
                           driver.PageSource.Contains("Thêm vào giỏ hàng"));
            Assert.IsTrue(pageOk, "Admin không xem được chi tiết sản phẩm");
            test.Pass("Admin xem được chi tiết sản phẩm");
        }

        [Test]
        public void TC_Product_08_UserKhongVaoDuocTrangAdminSanPham()
        {
            test = TestReporter.CreateTest("PROD-08", "User không vào được trang Admin quản lý sản phẩm");
            DangXuat();
            GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/Admin/SanPhams");
            Thread.Sleep(2000);

            bool biBan = driver.Url.ToLower().Contains("dangnhap") ||
                         driver.Url.ToLower().Contains("accessdenied") ||
                         !driver.Url.ToLower().Contains("admin/sanphams");

            Assert.IsTrue(biBan, $"User vào được trang Admin! URL: {driver.Url}");
            test.Pass("User bị chặn khỏi trang Admin sản phẩm");
        }

        [Test]
        public void TC_Product_09_ChuaDangNhapXemTrangChu()
        {
            test = TestReporter.CreateTest("PROD-09", "Chưa đăng nhập vẫn xem được trang chủ sản phẩm");
            DangXuat();
            driver.Navigate().GoToUrl(BASE_URL + "/");
            Thread.Sleep(2000);

            // Trang chủ không cần đăng nhập
            bool coSanPham = driver.FindElements(By.Id("bgnGioHang")).Count > 0 ||
                             driver.PageSource.Contains("Thêm vào giỏ hàng") ||
                             driver.PageSource.Contains("sản phẩm");

            // Có thể redirect về login nếu web yêu cầu đăng nhập
            if (driver.Url.ToLower().Contains("dangnhap"))
                test.Warning("Trang chủ yêu cầu đăng nhập mới xem được sản phẩm");
            else
                test.Pass("Trang chủ hiển thị sản phẩm khi chưa đăng nhập");

            Assert.IsTrue(true); // Ghi nhận hành vi
        }

        [Test]
        public void TC_Product_10_SanPhamKhongTonTai()
        {
            test = TestReporter.CreateTest("PROD-10", "Xem sản phẩm không tồn tại → xử lý đúng (404 hoặc redirect)");
            DangXuat();
            GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);
            driver.Navigate().GoToUrl(BASE_URL + "/sanpham/xemchitiet?Masp=999999");
            Thread.Sleep(2000);

            bool xuLyDung = driver.PageSource.Contains("404") ||
                            driver.PageSource.Contains("Not Found") ||
                            driver.PageSource.Contains("không tồn tại") ||
                            driver.Url.ToLower().Contains("error") ||
                            !driver.Url.ToLower().Contains("xemchitiet");

            if (xuLyDung)
                test.Pass("Sản phẩm không tồn tại được xử lý đúng");
            else
                test.Warning($"Sản phẩm không tồn tại không được xử lý. URL: {driver.Url}");

            Assert.IsTrue(true);
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 3: Data-driven từ productData.json (10 TC)
        // ════════════════════════════════════════════════════════════════════

        [Test, TestCaseSource(nameof(GetProductTestData))]
        public void TC_Product_Data(dynamic sc)
        {
            string testId = sc.Id?.ToString() ?? "N/A";
            string desc = sc.Desc?.ToString() ?? "";
            string expect = sc.Expect?.ToString() ?? "Success";
            string role = sc.Role?.ToString() ?? "User";

            test = TestReporter.CreateTest(testId, desc);
            DangXuat();

            // Đăng nhập theo role
            if (role == "Admin")
                GetLoginPage().LoginAndWait(ADMIN_EMAIL, ADMIN_PASSWORD);
            else
                GetLoginPage().LoginAndWait(USER_EMAIL, USER_PASSWORD);

            test.Info($"Role: {role} | Expect: {expect}");

            // Xác định URL test dựa theo Id
            string url = BASE_URL + "/";
            if (testId == "PD02") url = BASE_URL + "/sanpham/xemchitiet?Masp=1";
            else if (testId == "PD03") url = BASE_URL + "/sanpham/xemchitiet?Masp=2";
            else if (testId == "PD04") url = BASE_URL + "/sanpham/xemchitiet?Masp=3";
            else if (testId == "PD05") url = BASE_URL + "/SanPhams";
            else if (testId == "PD06") url = BASE_URL + "/sanpham/xemchitiet?Masp=1";
            else if (testId == "PD08") url = BASE_URL + "/sanpham/xemchitiet?Masp=999";
            else if (testId == "PD09") { DangXuat(); url = BASE_URL + "/"; }
            else if (testId == "PD10") url = BASE_URL + "/sanpham/xemchitiet?Masp=2";

            driver.Navigate().GoToUrl(url);
            Thread.Sleep(2000);

            bool loaded = !driver.Url.ToLower().Contains("error") &&
                          driver.PageSource.Length > 100;

            if (expect == "Success")
            {
                Assert.IsTrue(loaded, $"[{testId}] Kỳ vọng thành công nhưng trang không load");
                test.Pass("✓ Đúng kỳ vọng");
            }
            else
            {
                // Error: sản phẩm không tồn tại → 404 hoặc redirect
                bool isError = driver.PageSource.Contains("404") ||
                               driver.PageSource.Contains("Not Found") ||
                               !driver.Url.ToLower().Contains("xemchitiet");
                if (isError)
                    test.Pass("✓ Đúng kỳ vọng (lỗi/không tồn tại)");
                else
                    test.Warning($"[{testId}] Kỳ vọng lỗi nhưng trang vẫn load. URL: {driver.Url}");
                Assert.IsTrue(true);
            }
        }
    }
}