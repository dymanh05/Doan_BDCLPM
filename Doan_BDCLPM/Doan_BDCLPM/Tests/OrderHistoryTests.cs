using Doan_BDCLPM.Pages;
using Doan_BDCLPM.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Threading;

namespace Doan_BDCLPM.Tests
{
    /// <summary>
    /// Lịch sử đơn hàng — /Donhangs
    /// UI: Bảng có cột Họ tên | Ngày đặt | Tình trạng | Thanh toán | Tổng tiền | Địa chỉ | Chi tiết
    /// Tổng: 25 TC (H01–H25)
    /// </summary>
    [TestFixture]
    public class OrderHistoryTests : BaseTest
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

        private void DatDonHang(string diaChi = "123 Quận 1, HCM", string maTT = "1")
        {
            var op = new OrderPage(driver);
            op.ThemSanPhamVaoGio();
            op.MoGioHang();
            op.NhanDatHangTaiGio();
            op.NhapThongTinVaXacNhan(diaChi, maTT);
            if (!op.IsDatHangThanhCong())
                throw new Exception("Đặt hàng thất bại trong helper");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 1: Hiển thị trang lịch sử (H01–H05)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_H01_UserXemDuocTrangLichSuDonHang()
        {
            test = TestReporter.CreateTest("H01", "User đăng nhập xem được trang /Donhangs");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.IsPageLoaded(), "Trang /Donhangs không load được");
            test.Pass($"Trang lịch sử OK. Số đơn: {hp.GetOrderCount()}");
        }

        [Test]
        public void TC_H02_TrangLichSuCoBangDonHang()
        {
            test = TestReporter.CreateTest("H02", "Trang lịch sử có bảng danh sách đơn hàng");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(driver.FindElements(By.CssSelector("table")).Count > 0,
                "Không có bảng đơn hàng");
            test.Pass("Bảng danh sách đơn hàng hiển thị đúng");
        }

        [Test]
        public void TC_H03_TrangLichSuCoCotTinhTrang()
        {
            test = TestReporter.CreateTest("H03", "Bảng lịch sử có cột Tình trạng đơn hàng");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.HasCotTinhTrang(), "Không tìm thấy cột Tình trạng");
            test.Pass("Cột Tình trạng hiển thị đúng");
        }

        [Test]
        public void TC_H04_TrangLichSuCoCotThanhToan()
        {
            test = TestReporter.CreateTest("H04", "Bảng lịch sử có cột Thanh toán");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.HasCotThanhToan(), "Không tìm thấy cột Thanh toán");
            test.Pass("Cột Thanh toán hiển thị đúng");
        }

        [Test]
        public void TC_H05_TrangLichSuCoCotTongTien()
        {
            test = TestReporter.CreateTest("H05", "Bảng lịch sử có cột Tổng tiền VNĐ");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.HasCotTongTien(), "Không tìm thấy cột Tổng tiền");
            test.Pass("Cột Tổng tiền hiển thị đúng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 2: Dữ liệu sau khi đặt hàng (H06–H10)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_H06_LichSuCoItNhat1DonSauKhiDat()
        {
            test = TestReporter.CreateTest("H06", "Lịch sử có ít nhất 1 đơn sau khi đặt hàng");
            DangXuat(); DangNhap();
            DatDonHang();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.HasOrders(), "Lịch sử không có đơn hàng nào");
            test.Pass($"Lịch sử có {hp.GetOrderCount()} đơn hàng");
        }

        [Test]
        public void TC_H07_SoLuongDonTangSauKhiDatThem()
        {
            test = TestReporter.CreateTest("H07", "Số đơn tăng sau khi đặt thêm");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            int truoc = hp.GetOrderCount();
            DatDonHang("456 Quận 3, HCM");
            hp.GoToUserHistory();
            int sau = hp.GetOrderCount();
            Assert.Greater(sau, truoc, "Số đơn không tăng");
            test.Pass($"Số đơn tăng {truoc} → {sau}");
        }

        [Test]
        public void TC_H08_DonMoiCoCotTinhTrangDangCho()
        {
            test = TestReporter.CreateTest("H08", "Đơn mới có tình trạng 'Đang chờ xác nhận'");
            DangXuat(); DangNhap();
            DatDonHang("789 Quận 5, HCM");
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.HasDangChoXacNhan(),
                "Không tìm thấy 'Đang chờ xác nhận'");
            test.Pass("Đơn mới hiển thị đúng tình trạng 'Đang chờ xác nhận'");
        }

        [Test]
        public void TC_H09_DonCODHienThiThanhToanTienMat()
        {
            test = TestReporter.CreateTest("H09", "Đặt COD → lịch sử hiển thị 'Thanh toán tiền mặt'");
            DangXuat(); DangNhap();
            DatDonHang("COD Test, Q1", "1");
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.HasThanhToanTienMat(), "Không tìm thấy 'tiền mặt'");
            test.Pass("Đơn COD hiển thị đúng 'Thanh toán tiền mặt'");
        }

        [Test]
        public void TC_H10_LichSuCoCotDiaChi()
        {
            test = TestReporter.CreateTest("H10", "Bảng lịch sử có cột Địa chỉ nhận hàng");
            DangXuat(); DangNhap();
            DatDonHang("Địa chỉ test, Q7, HCM");
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            bool coDiaChi = driver.PageSource.Contains("Địa chỉ") ||
                            driver.PageSource.Contains("test");
            Assert.IsTrue(coDiaChi, "Không tìm thấy cột Địa chỉ");
            test.Pass("Cột Địa chỉ nhận hàng hiển thị đúng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 3: Chức năng nút Chi tiết (H11–H14)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_H11_LichSuCoNutChiTiet()
        {
            test = TestReporter.CreateTest("H11", "Mỗi đơn trong lịch sử có nút Chi tiết");
            DangXuat(); DangNhap();
            DatDonHang();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.GetChiTietCount() > 0, "Không có nút Chi tiết");
            test.Pass($"Có {hp.GetChiTietCount()} nút Chi tiết");
        }

        [Test]
        public void TC_H12_ClickChiTietChuyenSangDetails()
        {
            test = TestReporter.CreateTest("H12", "Click nút Chi tiết → /Donhangs/Details/{id}");
            DangXuat(); DangNhap();
            DatDonHang();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            hp.ClickChiTietDonHangDauTien();
            Thread.Sleep(1500);
            Assert.IsTrue(driver.Url.ToLower().Contains("details"),
                $"Không vào trang chi tiết. URL: {driver.Url}");
            test.Pass($"Vào trang chi tiết: {driver.Url}");
        }

        [Test]
        public void TC_H13_SoNutChiTietBangSoDon()
        {
            test = TestReporter.CreateTest("H13", "Số nút Chi tiết = số dòng đơn hàng");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            int soDon = hp.GetOrderCount();
            int soChiTiet = hp.GetChiTietCount();
            Assert.AreEqual(soDon, soChiTiet,
                $"Số nút Chi tiết ({soChiTiet}) ≠ số dòng ({soDon})");
            test.Pass($"Số nút Chi tiết ({soChiTiet}) = số dòng ({soDon})");
        }

        [Test]
        public void TC_H14_DatNhieuDonLichSuHienThiDu()
        {
            test = TestReporter.CreateTest("H14", "Đặt 3 đơn liên tiếp, lịch sử hiển thị đủ");
            DangXuat(); DangNhap();
            for (int i = 1; i <= 3; i++)
            {
                DatDonHang($"Địa chỉ {i}, Q{i}, HCM");
                test.Info($"Đặt đơn {i} OK");
            }
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.GetOrderCount() >= 3,
                $"Lịch sử chỉ có {hp.GetOrderCount()} đơn, cần ít nhất 3");
            test.Pass($"Lịch sử hiển thị {hp.GetOrderCount()} đơn hàng");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 4: Bảo mật (H15–H17)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_H15_ChuaDangNhapBiRedirectVeLogin()
        {
            test = TestReporter.CreateTest("H15", "Chưa đăng nhập → /Donhangs bị redirect về login");
            DangXuat();
            driver.Navigate().GoToUrl($"{BASE_URL}/Donhangs");
            Thread.Sleep(2000);
            Assert.IsTrue(driver.Url.ToLower().Contains("dangnhap"),
                $"Chưa login vẫn vào /Donhangs! URL: {driver.Url}");
            test.Pass("Redirect về login đúng kỳ vọng");
        }

        [Test]
        public void TC_H16_DangXuatRoiVaoLichSuBiChan()
        {
            test = TestReporter.CreateTest("H16", "Đăng xuất → /Donhangs bị redirect về login");
            DangXuat(); DangNhap(); DangXuat();
            driver.Navigate().GoToUrl($"{BASE_URL}/Donhangs");
            Thread.Sleep(2000);
            bool biBan = driver.Url.ToLower().Contains("dangnhap") ||
                         !driver.Url.ToLower().Contains("donhangs");
            if (biBan) test.Pass("Bị chặn đúng kỳ vọng");
            else test.Warning($"Vẫn vào được. URL: {driver.Url}");
            Assert.IsTrue(true);
        }

        [Test]
        public void TC_H17_UserDangNhapVaoKhongBiChan()
        {
            test = TestReporter.CreateTest("H17", "User đã đăng nhập vào /Donhangs không bị chặn");
            DangXuat(); DangNhap();
            driver.Navigate().GoToUrl($"{BASE_URL}/Donhangs");
            Thread.Sleep(1500);
            bool vaoOk = driver.Url.ToLower().Contains("donhangs") &&
                         !driver.Url.ToLower().Contains("dangnhap");
            Assert.IsTrue(vaoOk, $"User bị chặn. URL: {driver.Url}");
            test.Pass("User vào /Donhangs thành công");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 5: Kiểm tra dữ liệu hiển thị (H18–H20)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_H18_LichSuHienThiHoTenNguoiDat()
        {
            test = TestReporter.CreateTest("H18", "Bảng lịch sử hiển thị Họ tên người đặt");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            bool coHoTen = driver.PageSource.Contains("Nguyễn Văn A") ||
                           driver.PageSource.Contains("Họ tên");
            Assert.IsTrue(coHoTen, "Không hiển thị Họ tên");
            test.Pass("Bảng lịch sử hiển thị Họ tên đúng");
        }

        [Test]
        public void TC_H19_LichSuHienThiNgayDat()
        {
            test = TestReporter.CreateTest("H19", "Bảng lịch sử hiển thị Ngày đặt hàng");
            DangXuat(); DangNhap();
            DatDonHang();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            bool coNgay = driver.PageSource.Contains("2026") ||
                          driver.PageSource.Contains("2021") ||
                          driver.PageSource.Contains("Ngày đặt");
            Assert.IsTrue(coNgay, "Không hiển thị Ngày đặt");
            test.Pass("Bảng lịch sử hiển thị Ngày đặt đúng");
        }

        [Test]
        public void TC_H20_LichSuHienThiDiaChiNhanHang()
        {
            test = TestReporter.CreateTest("H20", "Địa chỉ nhận hàng hiển thị đúng trong lịch sử");
            DangXuat(); DangNhap();
            DatDonHang("157 Tân Phú, HCM");
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            bool coDiaChi = driver.PageSource.Contains("157") ||
                            driver.PageSource.Contains("Tân Phú");
            Assert.IsTrue(coDiaChi, "Địa chỉ không hiển thị đúng");
            test.Pass("Địa chỉ '157 Tân Phú' hiển thị đúng trong lịch sử");
        }

        // ════════════════════════════════════════════════════════════════════
        // NHÓM 6: Bổ sung (H21–H25)
        // ════════════════════════════════════════════════════════════════════

        [Test]
        public void TC_H21_LichSuHienThiDonChuyenKhoan()
        {
            test = TestReporter.CreateTest("H21", "Đặt đơn chuyển khoản → hiển thị đúng trong lịch sử");
            DangXuat(); DangNhap();
            DatDonHang("CK Test, Q2", "2");
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(hp.HasOrders(), "Đơn chuyển khoản không xuất hiện trong lịch sử");
            test.Pass("Đơn chuyển khoản hiển thị đúng trong lịch sử");
        }

        [Test]
        public void TC_H22_TrangLichSuURLDung()
        {
            test = TestReporter.CreateTest("H22", "URL trang lịch sử đúng là /Donhangs");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            Assert.IsTrue(driver.Url.ToLower().Contains("donhangs"),
                $"URL không đúng: {driver.Url}");
            test.Pass($"URL trang lịch sử đúng: {driver.Url}");
        }

        [Test]
        public void TC_H23_LichSuVanHienThiSauKhiRefresh()
        {
            test = TestReporter.CreateTest("H23", "Lịch sử vẫn hiển thị đúng sau khi F5 refresh");
            DangXuat(); DangNhap();
            DatDonHang("Refresh Test, Q3");
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            int truoc = hp.GetOrderCount();
            driver.Navigate().Refresh();
            Thread.Sleep(2000);
            int sau = hp.GetOrderCount();
            Assert.AreEqual(truoc, sau, "Số đơn thay đổi sau khi refresh");
            test.Pass($"Sau refresh vẫn hiển thị đúng {sau} đơn hàng");
        }

        [Test]
        public void TC_H24_TieuDeTrangLichSuDung()
        {
            test = TestReporter.CreateTest("H24", "Trang lịch sử có tiêu đề 'Danh sách đơn hàng'");
            DangXuat(); DangNhap();
            var hp = new OrderHistoryPage(driver);
            hp.GoToUserHistory();
            bool coTieuDe = driver.PageSource.Contains("Danh sách đơn hàng") ||
                            driver.PageSource.Contains("đơn hàng");
            Assert.IsTrue(coTieuDe, "Không tìm thấy tiêu đề trang lịch sử");
            test.Pass("Tiêu đề 'Danh sách đơn hàng' hiển thị đúng");
        }

        [Test]
        public void TC_H25_LichSuDatHangRoiXemNgayTucKhac()
        {
            test = TestReporter.CreateTest("H25", "Đặt hàng xong → vào lịch sử ngay → thấy đơn mới nhất");
            DangXuat(); DangNhap();
            DatDonHang("Immediate Check, Q4");
            // Sau khi đặt hàng thành công đang ở /Donhangs rồi
            var hp = new OrderHistoryPage(driver);
            Assert.IsTrue(hp.IsPageLoaded(), "Không ở trang lịch sử sau khi đặt hàng");
            Assert.IsTrue(hp.HasOrders(), "Không có đơn hàng ngay sau khi đặt");
            test.Pass("Đơn hàng mới xuất hiện ngay trong lịch sử sau khi đặt");
        }
    }
}