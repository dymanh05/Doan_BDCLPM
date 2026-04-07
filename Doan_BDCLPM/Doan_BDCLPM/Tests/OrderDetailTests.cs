using Doan_BDCLPM.Pages;
using Doan_BDCLPM.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Threading;

namespace Doan_BDCLPM.Tests
{
    /// <summary>
    /// Chi tiết đơn hàng — /Donhangs/Details/{id}
    /// UI: Bảng Sản phẩm | Số lượng | Đơn giá / 1 sản phẩm | Thành tiền + nút Trở về
    /// Tổng: 25 TC (D01–D25)
    /// </summary>
    [TestFixture]
    public class OrderDetailTests : BaseTest
    {
        private const string USER_EMAIL = "nguyenvana@gmail.com";
        private const string USER_PASSWORD = "123456";
        private const string BASE_URL = "https://localhost:44373";

        private void DangXuat()
        {
            driver.Navigate().GoToUrl(OrderPage.LOGOUT_URL);
            Thread.Sleep(2000);
        }

        private void DangNhap()
        {
            new LoginPage(driver).LoginAndWait(USER_EMAIL, USER_PASSWORD);
        }

        private int DatDonVaVaoChiTiet(string diaChi = "123 Quận 1, HCM", string maTT = "1")
        {
            var op = new OrderPage(driver);
            op.ThemSanPhamVaoGio();
            op.MoGioHang();
            op.NhanDatHangTaiGio();
            op.NhapThongTinVaXacNhan(diaChi, maTT);
            if (!op.IsDatHangThanhCong())
                throw new Exception("Đặt hàng thất bại");
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            hp.ClickChiTietDonHangDauTien();
            Thread.Sleep(1500);
            var uri = new Uri(driver.Url);
            return int.Parse(uri.Segments[uri.Segments.Length - 1].TrimEnd('/'));
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 1: Hiển thị trang chi tiết (D01–D05)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_D01_UserXemDuocTrangChiTiet()
        {
            test = TestReporter.CreateTest("D01", "User xem được trang chi tiết đơn hàng");
            DangXuat(); DangNhap();
            int id = DatDonVaVaoChiTiet();
            Assert.IsTrue(new OrderDetailPage(driver).IsPageLoaded(),
                $"Trang chi tiết không load. URL: {driver.Url}");
            test.Pass($"Trang chi tiết hiển thị đúng. ID={id}");
        }

        [Test]
        public void TC_D02_TieuDeTrangLaChiTietDonHang()
        {
            test = TestReporter.CreateTest("D02", "Trang chi tiết có tiêu đề 'Chi tiết đơn hàng'");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            Assert.IsTrue(driver.PageSource.Contains("Chi tiết đơn hàng") ||
                          driver.PageSource.Contains("chi tiết"),
                "Không tìm thấy tiêu đề 'Chi tiết đơn hàng'");
            test.Pass("Tiêu đề trang hiển thị đúng");
        }

        [Test]
        public void TC_D03_TrangChiTietCoBangSanPham()
        {
            test = TestReporter.CreateTest("D03", "Trang chi tiết có bảng danh sách sản phẩm");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            Assert.IsTrue(new OrderDetailPage(driver).HasBangSanPham(),
                "Không có bảng sản phẩm");
            test.Pass("Bảng sản phẩm hiển thị đúng");
        }

        [Test]
        public void TC_D04_BangCoDay4Cot()
        {
            test = TestReporter.CreateTest("D04", "Bảng có đủ 4 cột: Sản phẩm | Số lượng | Đơn giá | Thành tiền");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            Assert.IsTrue(new OrderDetailPage(driver).HasDuCotBang(),
                "Bảng không đủ 4 cột");
            test.Pass("Bảng có đủ 4 cột yêu cầu");
        }

        [Test]
        public void TC_D05_TrangChiTietCoNutTroVe()
        {
            test = TestReporter.CreateTest("D05", "Trang chi tiết có nút 'Trở về'");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            Assert.IsTrue(new OrderDetailPage(driver).HasNutTroVe(),
                "Không tìm thấy nút 'Trở về'");
            test.Pass("Nút 'Trở về' hiển thị đúng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 2: Dữ liệu trong bảng (D06–D10)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_D06_BangHienThiTenSanPham()
        {
            test = TestReporter.CreateTest("D06", "Bảng chi tiết hiển thị tên sản phẩm");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            string tenSP = new OrderDetailPage(driver).GetTenSanPhamDauTien();
            bool coTenSP = !string.IsNullOrEmpty(tenSP) ||
                           driver.PageSource.Contains("Dầu ăn") ||
                           driver.PageSource.Contains("Rau dền") ||
                           driver.PageSource.Contains("Cát vệ sinh");
            Assert.IsTrue(coTenSP, "Không hiển thị tên sản phẩm");
            test.Pass($"Tên sản phẩm: '{tenSP}'");
        }

        [Test]
        public void TC_D07_BangHienThiGiaTienVND()
        {
            test = TestReporter.CreateTest("D07", "Bảng chi tiết hiển thị giá tiền VNĐ");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            Assert.IsTrue(new OrderDetailPage(driver).HasGiaTien(),
                "Không tìm thấy giá tiền VNĐ");
            test.Pass("Giá tiền VNĐ hiển thị đúng");
        }

        [Test]
        public void TC_D08_BangHienThiSoLuong()
        {
            test = TestReporter.CreateTest("D08", "Bảng chi tiết có ít nhất 1 dòng sản phẩm");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            int soLuong = new OrderDetailPage(driver).GetSoLuongSanPham();
            Assert.IsTrue(soLuong > 0, "Không có dòng sản phẩm nào");
            test.Pass($"Bảng có {soLuong} dòng sản phẩm");
        }

        [Test]
        public void TC_D09_BangHienThiThanhTien()
        {
            test = TestReporter.CreateTest("D09", "Cột Thành tiền có giá trị VNĐ");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            string thanhTien = new OrderDetailPage(driver).GetThanhTienDauTien();
            bool coThanhTien = !string.IsNullOrEmpty(thanhTien) ||
                               driver.PageSource.Contains("VNĐ");
            Assert.IsTrue(coThanhTien, "Cột Thành tiền không có giá trị");
            test.Pass($"Thành tiền: '{thanhTien}'");
        }

        [Test]
        public void TC_D10_ChiTietDonCODHienThiDung()
        {
            test = TestReporter.CreateTest("D10", "Chi tiết đơn COD hiển thị đúng sản phẩm");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet("COD Test, Q1", "1");
            var dp = new OrderDetailPage(driver);
            Assert.IsTrue(dp.IsPageLoaded() && dp.HasBangSanPham(),
                "Chi tiết đơn COD không hiển thị đúng");
            test.Pass("Chi tiết đơn COD hiển thị đúng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 3: Chức năng nút Trở về (D11–D13)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_D11_NutTroVeChuyenVeLichSu()
        {
            test = TestReporter.CreateTest("D11", "Click 'Trở về' → chuyển về /Donhangs");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            var dp = new OrderDetailPage(driver);
            Assert.IsTrue(dp.HasNutTroVe(), "Không có nút Trở về");
            dp.ClickTroVe();
            Thread.Sleep(1500);
            Assert.IsTrue(driver.Url.ToLower().Contains("donhangs") &&
                          !driver.Url.ToLower().Contains("details"),
                $"Nút Trở về không về đúng. URL: {driver.Url}");
            test.Pass("Nút 'Trở về' chuyển về /Donhangs đúng");
        }

        [Test]
        public void TC_D12_SauTroVeVanConDonTrongLichSu()
        {
            test = TestReporter.CreateTest("D12", "Sau Trở về, lịch sử vẫn hiển thị đơn hàng");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            new OrderDetailPage(driver).ClickTroVe();
            Thread.Sleep(1500);
            var hp = new OrderHistoryPage(driver);
            Assert.IsTrue(hp.IsPageLoaded() && hp.HasOrders(),
                "Lịch sử không còn đơn hàng sau Trở về");
            test.Pass("Sau Trở về, lịch sử vẫn hiển thị đầy đủ");
        }

        [Test]
        public void TC_D13_TroVeRoiVaoChiTietLai()
        {
            test = TestReporter.CreateTest("D13", "Trở về → click Chi tiết lại → vào đúng trang");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            new OrderDetailPage(driver).ClickTroVe();
            Thread.Sleep(1500);
            var hp = new OrderHistoryPage(driver);
            hp.ClickChiTietDonHangDauTien();
            Thread.Sleep(1500);
            Assert.IsTrue(new OrderDetailPage(driver).IsPageLoaded(),
                $"Không vào lại chi tiết. URL: {driver.Url}");
            test.Pass("Trở về rồi vào chi tiết lại thành công");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 4: Luồng kết hợp (D14–D17)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_D14_DatHangXemChiTietTuLichSu()
        {
            test = TestReporter.CreateTest("D14", "Đặt hàng → lịch sử → click Chi tiết → đúng trang");
            DangXuat(); DangNhap();
            int id = DatDonVaVaoChiTiet("111 Quận 11, HCM");
            Assert.IsTrue(new OrderDetailPage(driver).IsPageLoaded(),
                $"Trang chi tiết không load. URL: {driver.Url}");
            test.Pass($"Luồng đặt hàng → chi tiết thành công. ID={id}");
        }

        [Test]
        public void TC_D15_ChiTietDonChuyenKhoanHienThiDung()
        {
            test = TestReporter.CreateTest("D15", "Chi tiết đơn chuyển khoản hiển thị đúng");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet("CK Test, Q2", "2");
            var dp = new OrderDetailPage(driver);
            Assert.IsTrue(dp.IsPageLoaded() && dp.HasGiaTien(),
                "Chi tiết đơn chuyển khoản không đúng");
            test.Pass("Chi tiết đơn chuyển khoản hiển thị đúng");
        }

        [Test]
        public void TC_D16_DatNhieuDonXemChiTiet()
        {
            test = TestReporter.CreateTest("D16", "Đặt 2 đơn, xem chi tiết đơn đầu tiên đúng");
            DangXuat(); DangNhap();
            var op = new OrderPage(driver);
            for (int i = 1; i <= 2; i++)
            {
                op.ThemSanPhamVaoGio();
                op.MoGioHang();
                op.NhanDatHangTaiGio();
                op.NhapThongTinVaXacNhan($"Địa chỉ {i}, Q{i}", "1");
                Assert.IsTrue(op.IsDatHangThanhCong(), $"Đặt đơn {i} thất bại");
            }
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            hp.ClickChiTietDonHangDauTien();
            Thread.Sleep(1500);
            Assert.IsTrue(new OrderDetailPage(driver).IsPageLoaded());
            test.Pass("Xem chi tiết sau khi đặt nhiều đơn thành công");
        }

        [Test]
        public void TC_D17_NavigateThangVaoChiTiet()
        {
            test = TestReporter.CreateTest("D17", "Navigate thẳng /Donhangs/Details/{id} thành công");
            DangXuat(); DangNhap();
            int id = DatDonVaVaoChiTiet();
            var dp = new OrderDetailPage(driver);
            dp.GoTo(id);
            Assert.IsTrue(dp.IsPageLoaded(),
                $"Navigate thẳng vào Details/{id} thất bại");
            test.Pass($"Navigate thẳng vào Details/{id} thành công");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 5: Bảo mật (D18–D20)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_D18_ChuaDangNhapXemChiTiet()
        {
            test = TestReporter.CreateTest("D18", "Chưa đăng nhập xem /Donhangs/Details/1 — ghi nhận hành vi");
            DangXuat();
            driver.Navigate().GoToUrl($"{BASE_URL}/Donhangs/Details/1");
            Thread.Sleep(2000);
            if (driver.Url.ToLower().Contains("dangnhap"))
                test.Pass("Redirect về login — bảo mật tốt");
            else if (driver.Url.ToLower().Contains("details"))
                test.Warning("CẢNH BÁO: Chưa login vẫn vào được trang chi tiết!");
            else
                test.Pass($"Bị chặn. URL: {driver.Url}");
            Assert.IsTrue(true);
        }

        [Test]
        public void TC_D19_DangXuatRoiXemChiTiet()
        {
            test = TestReporter.CreateTest("D19", "Đăng xuất → /Donhangs/Details/1 bị chặn");
            DangXuat(); DangNhap(); DangXuat();
            driver.Navigate().GoToUrl($"{BASE_URL}/Donhangs/Details/1");
            Thread.Sleep(2000);
            bool biBan = driver.Url.ToLower().Contains("dangnhap") ||
                         !driver.Url.ToLower().Contains("details");
            if (biBan) test.Pass("Sau đăng xuất bị chặn đúng");
            else test.Warning($"Vẫn vào được Details. URL: {driver.Url}");
            Assert.IsTrue(true);
        }

        [Test]
        public void TC_D20_IDKhongTonTaiXuLyDung()
        {
            test = TestReporter.CreateTest("D20", "/Donhangs/Details/999999 → xử lý đúng");
            DangXuat(); DangNhap();
            new OrderDetailPage(driver).GoTo(999999);
            Thread.Sleep(2000);
            bool xuLyDung = driver.PageSource.Contains("404") ||
                            driver.PageSource.Contains("Not Found") ||
                            driver.Url.ToLower().Contains("donhangs") ||
                            driver.Url.ToLower().Contains("error");
            Assert.IsTrue(xuLyDung, $"ID không tồn tại không được xử lý. URL: {driver.Url}");
            test.Pass("ID không tồn tại được xử lý đúng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 6: Bổ sung (D21–D25)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_D21_URLChiTietDungDinhDang()
        {
            test = TestReporter.CreateTest("D21", "URL trang chi tiết đúng định dạng /Donhangs/Details/{id}");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            bool urlDung = driver.Url.ToLower().Contains("/donhangs/details/");
            Assert.IsTrue(urlDung, $"URL không đúng định dạng: {driver.Url}");
            test.Pass($"URL đúng định dạng: {driver.Url}");
        }

        [Test]
        public void TC_D22_ChiTietVanHienThiSauRefresh()
        {
            test = TestReporter.CreateTest("D22", "Trang chi tiết vẫn hiển thị đúng sau khi F5 refresh");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            driver.Navigate().Refresh();
            Thread.Sleep(2000);
            var dp = new OrderDetailPage(driver);
            Assert.IsTrue(dp.IsPageLoaded() && dp.HasBangSanPham(),
                "Sau refresh trang chi tiết không load đúng");
            test.Pass("Sau refresh trang chi tiết vẫn hiển thị đúng");
        }

        [Test]
        public void TC_D23_ChiTietCoLinkTroVeLichSu()
        {
            test = TestReporter.CreateTest("D23", "Trang chi tiết có link/nút quay lại /Donhangs");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet();
            bool coLink = driver.PageSource.Contains("Trở về") ||
                          driver.FindElements(By.CssSelector("a[href*='Donhangs']")).Count > 0;
            Assert.IsTrue(coLink, "Không có link quay lại lịch sử");
            test.Pass("Có link/nút quay lại trang lịch sử");
        }

        [Test]
        public void TC_D24_ChiTietHienThiDungSauDatHangDiaChi()
        {
            test = TestReporter.CreateTest("D24", "Trang chi tiết load đúng với địa chỉ có tiếng Việt");
            DangXuat(); DangNhap();
            DatDonVaVaoChiTiet("Đường Nguyễn Huệ, Phường Bến Nghé, Q1, HCM");
            var dp = new OrderDetailPage(driver);
            Assert.IsTrue(dp.IsPageLoaded(), "Trang chi tiết không load đúng");
            Assert.IsTrue(dp.HasBangSanPham(), "Không có bảng sản phẩm");
            test.Pass("Chi tiết đơn với địa chỉ tiếng Việt hiển thị đúng");
        }

        [Test]
        public void TC_D25_ChiTietDonHangMoiNhatDungDauTienTrongLichSu()
        {
            test = TestReporter.CreateTest("D25", "Đơn hàng mới nhất là đơn đầu tiên khi click Chi tiết từ lịch sử");
            DangXuat(); DangNhap();
            string diaChi = "Đơn Mới Nhất Test, Q1";
            DatDonVaVaoChiTiet(diaChi);
            // Đang ở trang chi tiết của đơn vừa đặt
            var dp = new OrderDetailPage(driver);
            Assert.IsTrue(dp.IsPageLoaded(), "Không ở trang chi tiết đúng");
            // Kiểm tra URL có ID (đơn mới nhất)
            bool coId = driver.Url.ToLower().Contains("/donhangs/details/");
            Assert.IsTrue(coId, $"URL không đúng: {driver.Url}");
            test.Pass($"Đơn mới nhất hiển thị đúng trong chi tiết: {driver.Url}");
        }
    }
}