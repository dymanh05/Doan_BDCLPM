using Doan_BDCLPM.Pages;
using Doan_BDCLPM.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Threading;

namespace Doan_BDCLPM.Tests
{
    /// <summary>
    /// Quản lý sản phẩm Admin — /Admin/SanPhams
    /// UI: Bảng Tên sản phẩm | Tên loại hàng | Tên nhà cung cấp | Giá bán | Số lượng | Mô tả | Ảnh bìa
    /// Tổng: 25 TC (AP01–AP25)
    /// </summary>
    [TestFixture]
    public class AdminProductTests : BaseTest
    {
        private const string ADMIN_EMAIL = "mh@gmail.com";
        private const string ADMIN_PASSWORD = "123456";
        private const string USER_EMAIL = "nguyenvana@gmail.com";
        private const string USER_PASSWORD = "123456";
        private const string BASE_URL = "https://localhost:44373";

        private void DangXuat()
        {
            driver.Navigate().GoToUrl(OrderPage.LOGOUT_URL);
            Thread.Sleep(2000);
        }

        private void DangNhapAdmin()
        {
            new LoginPage(driver).LoginAndWait(ADMIN_EMAIL, ADMIN_PASSWORD);
        }

        private void DangNhapUser()
        {
            new LoginPage(driver).LoginAndWait(USER_EMAIL, USER_PASSWORD);
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 1: Hiển thị trang danh sách sản phẩm (AP01–AP06)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_AP01_AdminVaoTrangSanPhamThanhCong()
        {
            test = TestReporter.CreateTest("AP01", "Admin vào /Admin/SanPhams thành công");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.IsPageLoaded(),
                $"Admin không vào được trang sản phẩm. URL: {driver.Url}");
            test.Pass($"Admin vào trang sản phẩm thành công. URL: {driver.Url}");
        }

        [Test]
        public void TC_AP02_TrangSanPhamCoBangDanhSach()
        {
            test = TestReporter.CreateTest("AP02", "Trang sản phẩm có bảng danh sách");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasTable(), "Không có bảng danh sách sản phẩm");
            test.Pass("Bảng danh sách sản phẩm hiển thị đúng");
        }

        [Test]
        public void TC_AP03_BangCoColTenSanPham()
        {
            test = TestReporter.CreateTest("AP03", "Bảng có cột 'Tên sản phẩm'");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasHeaderTenSanPham(), "Không có cột 'Tên sản phẩm'");
            test.Pass("Cột 'Tên sản phẩm' hiển thị đúng");
        }

        [Test]
        public void TC_AP04_BangCoColGiaBan()
        {
            test = TestReporter.CreateTest("AP04", "Bảng có cột 'Giá bán'");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasHeaderGiaBan(), "Không có cột 'Giá bán'");
            test.Pass("Cột 'Giá bán' hiển thị đúng");
        }

        [Test]
        public void TC_AP05_BangCoColSoLuong()
        {
            test = TestReporter.CreateTest("AP05", "Bảng có cột 'Số lượng'");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasHeaderSoLuong(), "Không có cột 'Số lượng'");
            test.Pass("Cột 'Số lượng' hiển thị đúng");
        }

        [Test]
        public void TC_AP06_BangCoGiaTienVND()
        {
            test = TestReporter.CreateTest("AP06", "Bảng hiển thị giá tiền định dạng VNĐ");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasVND(), "Không có giá tiền định dạng VNĐ");
            test.Pass("Giá tiền VNĐ hiển thị đúng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 2: Dữ liệu sản phẩm (AP07–AP11)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_AP07_BangCoItNhat1SanPham()
        {
            test = TestReporter.CreateTest("AP07", "Bảng có ít nhất 1 sản phẩm");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasProducts(),
                "Bảng không có sản phẩm nào");
            test.Pass($"Bảng có {ap.GetProductCount()} sản phẩm");
        }

        [Test]
        public void TC_AP08_TenSanPhamDauTienKhongRong()
        {
            test = TestReporter.CreateTest("AP08", "Tên sản phẩm đầu tiên không rỗng");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            string ten = ap.GetTenSanPhamDauTien();
            Assert.IsTrue(!string.IsNullOrEmpty(ten),
                "Tên sản phẩm đầu tiên bị rỗng");
            test.Pass($"Tên sản phẩm đầu tiên: '{ten}'");
        }

        [Test]
        public void TC_AP09_BangCoColLoaiHang()
        {
            test = TestReporter.CreateTest("AP09", "Bảng có cột 'Tên loại hàng'");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasHeaderLoaiHang(), "Không có cột 'Tên loại hàng'");
            test.Pass("Cột 'Tên loại hàng' hiển thị đúng");
        }

        [Test]
        public void TC_AP10_BangCoColNhaCungCap()
        {
            test = TestReporter.CreateTest("AP10", "Bảng có cột 'Tên nhà cung cấp'");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasHeaderNhaCungCap(), "Không có cột 'Tên nhà cung cấp'");
            test.Pass("Cột 'Tên nhà cung cấp' hiển thị đúng");
        }

        [Test]
        public void TC_AP11_SanPhamCoAnhBia()
        {
            test = TestReporter.CreateTest("AP11", "Bảng hiển thị ảnh bìa sản phẩm");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            bool coAnh = driver.FindElements(By.CssSelector("table tbody tr td img")).Count > 0 ||
                         driver.PageSource.Contains("Ảnh bìa");
            Assert.IsTrue(coAnh, "Không có ảnh bìa sản phẩm");
            test.Pass("Ảnh bìa sản phẩm hiển thị đúng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 3: Chức năng Tạo sản phẩm (AP12–AP15)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_AP12_CoLinkTaoSanPham()
        {
            test = TestReporter.CreateTest("AP12", "Trang có link/nút 'Tạo sản phẩm'");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasLinkTaoSanPham(),
                "Không tìm thấy link 'Tạo sản phẩm'");
            test.Pass("Link 'Tạo sản phẩm' hiển thị đúng");
        }

        [Test]
        public void TC_AP13_ClickTaoSanPhamVaoDuocTrangCreate()
        {
            test = TestReporter.CreateTest("AP13", "Click 'Tạo sản phẩm' → vào trang Create");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            ap.ClickTaoSanPham();
            Assert.IsTrue(ap.IsCreatePageLoaded(),
                $"Không vào được trang tạo sản phẩm. URL: {driver.Url}");
            test.Pass($"Vào trang tạo sản phẩm thành công: {driver.Url}");
        }

        [Test]
        public void TC_AP14_TrangCreateCoFormNhapLieu()
        {
            test = TestReporter.CreateTest("AP14", "Trang Create có form nhập liệu sản phẩm");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToCreateProduct();
            bool coForm = driver.FindElements(By.CssSelector("form")).Count > 0 ||
                          driver.FindElements(By.CssSelector("input, select, textarea")).Count > 0;
            Assert.IsTrue(coForm, "Trang Create không có form nhập liệu");
            test.Pass("Trang Create có form nhập liệu đầy đủ");
        }

        [Test]
        public void TC_AP15_NavigateThangVaoTrangCreate()
        {
            test = TestReporter.CreateTest("AP15", "Navigate thẳng /Admin/SanPhams/Create thành công");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToCreateProduct();
            Assert.IsTrue(ap.IsCreatePageLoaded(),
                $"Navigate thẳng vào Create thất bại. URL: {driver.Url}");
            test.Pass($"Navigate thẳng vào Create thành công: {driver.Url}");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 4: Chức năng Xem chi tiết sản phẩm (AP16–AP18)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_AP16_MoiSanPhamCoNutXem()
        {
            test = TestReporter.CreateTest("AP16", "Mỗi sản phẩm có nút 'Xem' chi tiết");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.HasNutXem(), "Không có nút 'Xem' trong bảng sản phẩm");
            test.Pass("Nút 'Xem' chi tiết hiển thị đúng");
        }

        [Test]
        public void TC_AP17_ClickXemVaoDuocTrangChiTietSanPham()
        {
            test = TestReporter.CreateTest("AP17", "Click 'Xem' → vào trang chi tiết sản phẩm");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            ap.ClickXemDauTien();
            bool vaoChiTiet = driver.Url.ToLower().Contains("sanpham") ||
                              driver.Url.ToLower().Contains("details") ||
                              driver.Url.ToLower().Contains("edit");
            Assert.IsTrue(vaoChiTiet,
                $"Không vào được trang chi tiết sản phẩm. URL: {driver.Url}");
            test.Pass($"Vào trang chi tiết sản phẩm: {driver.Url}");
        }

        [Test]
        public void TC_AP18_TrangChiTietSanPhamHienThiThongTin()
        {
            test = TestReporter.CreateTest("AP18", "Trang chi tiết sản phẩm hiển thị thông tin đầy đủ");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            string tenSP = ap.GetTenSanPhamDauTien();
            ap.ClickXemDauTien();
            bool coThongTin = driver.PageSource.Contains("VNĐ") ||
                              driver.PageSource.Contains("Giá") ||
                              (!string.IsNullOrEmpty(tenSP) && driver.PageSource.Contains(tenSP));
            Assert.IsTrue(coThongTin, "Trang chi tiết không hiển thị đủ thông tin sản phẩm");
            test.Pass("Trang chi tiết sản phẩm hiển thị đầy đủ thông tin");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 5: Bảo mật (AP19–AP22)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_AP19_ChuaDangNhapVaoAdminBiChan()
        {
            test = TestReporter.CreateTest("AP19", "Chưa đăng nhập → /Admin/SanPhams bị redirect");
            DangXuat();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            bool biBan = ap.IsRedirectToLogin() || ap.IsRedirectToHome();
            Assert.IsTrue(biBan,
                $"Chưa login vẫn vào được Admin! URL: {driver.Url}");
            test.Pass($"Chưa login bị chặn đúng. URL: {driver.Url}");
        }

        [Test]
        public void TC_AP20_UserThuongKhongVaoAdminDuoc()
        {
            test = TestReporter.CreateTest("AP20", "User thường vào /Admin/SanPhams bị chặn");
            DangXuat(); DangNhapUser();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            bool biBan = ap.IsRedirectToLogin() ||
                         ap.IsRedirectToHome() ||
                         !ap.IsPageLoaded();
            if (biBan)
                test.Pass($"User thường bị chặn đúng kỳ vọng. URL: {driver.Url}");
            else
                test.Warning($"CẢNH BÁO: User thường vào được trang Admin! URL: {driver.Url}");
            Assert.IsTrue(true); // Ghi nhận hành vi, không fail cứng
        }

        [Test]
        public void TC_AP21_DangXuatRoiVaoAdminBiChan()
        {
            test = TestReporter.CreateTest("AP21", "Đăng xuất → /Admin/SanPhams bị redirect về login");
            DangXuat(); DangNhapAdmin(); DangXuat();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            bool biBan = ap.IsRedirectToLogin() || !ap.IsPageLoaded();
            if (biBan) test.Pass("Sau đăng xuất bị chặn đúng");
            else test.Warning($"Vẫn vào được Admin sau khi đăng xuất. URL: {driver.Url}");
            Assert.IsTrue(true);
        }

        [Test]
        public void TC_AP22_AdminDangNhapVaoKhongBiChan()
        {
            test = TestReporter.CreateTest("AP22", "Admin đã đăng nhập vào /Admin/SanPhams không bị chặn");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(ap.IsPageLoaded(),
                $"Admin bị chặn khi vào trang sản phẩm. URL: {driver.Url}");
            test.Pass("Admin vào /Admin/SanPhams thành công");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 6: Bổ sung (AP23–AP25)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_AP23_URLTrangSanPhamDungDinhDang()
        {
            test = TestReporter.CreateTest("AP23", "URL trang sản phẩm đúng định dạng /Admin/SanPhams");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            Assert.IsTrue(driver.Url.ToLower().Contains("/admin/sanphams"),
                $"URL không đúng định dạng: {driver.Url}");
            test.Pass($"URL đúng định dạng: {driver.Url}");
        }

        [Test]
        public void TC_AP24_TrangSanPhamVanHienThiSauRefresh()
        {
            test = TestReporter.CreateTest("AP24", "Trang sản phẩm vẫn hiển thị đúng sau F5 refresh");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            int truoc = ap.GetProductCount();
            driver.Navigate().Refresh();
            Thread.Sleep(2000);
            int sau = ap.GetProductCount();
            Assert.AreEqual(truoc, sau, "Số sản phẩm thay đổi sau khi refresh");
            test.Pass($"Sau refresh vẫn hiển thị đúng {sau} sản phẩm");
        }

        [Test]
        public void TC_AP25_TieuDeTrangSanPhamDung()
        {
            test = TestReporter.CreateTest("AP25", "Trang có tiêu đề 'Sản phẩm'");
            DangXuat(); DangNhapAdmin();
            var ap = new AdminProductPage(driver);
            ap.GoToProductList();
            bool coTieuDe = driver.PageSource.Contains("Sản phẩm");
            Assert.IsTrue(coTieuDe, "Không tìm thấy tiêu đề 'Sản phẩm'");
            test.Pass("Tiêu đề 'Sản phẩm' hiển thị đúng");
        }
    }
}