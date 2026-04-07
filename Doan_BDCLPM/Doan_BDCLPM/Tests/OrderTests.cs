using Doan_BDCLPM.Pages;
using Doan_BDCLPM.Utilities;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Doan_BDCLPM.Tests
{
    [TestFixture]
    public class OrderTests : BaseTest
    {
        private const string USER_EMAIL = "nguyenvana@gmail.com";
        private const string USER_PASSWORD = "123456";

        // Đọc dữ liệu từ TestData/orderData.json
        public static IEnumerable<object[]> GetOrderTestData()
        {
            var data = TestDataHelper.ReadJson("orderData.json");
            foreach (var item in data.TestScenarios)
                yield return new object[] { item };
        }

        [Test, TestCaseSource(nameof(GetOrderTestData))]
        public void Test_DatHang(dynamic sc)
        {
            string testId = sc.Id.ToString();
            string desc = sc.Desc.ToString();
            string diaChi = sc.DiaChi.ToString();
            string maTT = sc.Payment.ToString();
            string expect = sc.Expect.ToString();

            test = TestReporter.CreateTest(testId, desc);
            test.Info($"DiaChi='{diaChi}' | Payment='{maTT}' | Expect='{expect}'");

            var loginPage = new LoginPage(driver);
            var orderPage = new OrderPage(driver);

            try
            {
                // 1. Đăng nhập
                loginPage.LoginAndWait(USER_EMAIL, USER_PASSWORD);
                test.Info("Đăng nhập thành công");

                // 2. Thêm sản phẩm vào giỏ (MaSP=2, Rau dền, Soluong=10)
                orderPage.ThemSanPhamVaoGio();
                test.Info("Đã thêm sản phẩm vào giỏ");

                // 3. Mở giỏ hàng
                orderPage.MoGioHang();
                test.Info("Đã mở giỏ hàng");

                // 4. Nhấn Đặt hàng → sang trang thanh toán
                orderPage.NhanDatHangTaiGio();
                test.Info("Đang ở trang thanh toán");

                // 5. Nhập thông tin và xác nhận
                orderPage.NhapThongTinVaXacNhan(diaChi, maTT);
                test.Info("Đã nhập thông tin và submit");

                // 6. Kiểm tra kết quả
                switch (expect)
                {
                    case "Success":
                        bool thanhCong = orderPage.IsDatHangThanhCong();
                        Assert.IsTrue(thanhCong,
                            $"[{testId}] Kỳ vọng THÀNH CÔNG nhưng URL là: {driver.Url}");
                        test.Pass("Đặt hàng thành công — redirect về /Donhangs");
                        break;

                    case "Error":
                        bool coLoi = orderPage.IsHienThiLoi();
                        Assert.IsTrue(coLoi,
                            $"[{testId}] Kỳ vọng LỖI nhưng URL là: {driver.Url}");
                        test.Pass("Hệ thống chặn lỗi đúng kỳ vọng");
                        break;

                    case "LoginRedirect":
                        bool redirectLogin = orderPage.IsRedirectToLogin();
                        Assert.IsTrue(redirectLogin,
                            $"[{testId}] Kỳ vọng redirect LOGIN nhưng URL là: {driver.Url}");
                        test.Pass("Redirect về đăng nhập đúng kỳ vọng");
                        break;

                    default:
                        test.Skip($"Expect '{expect}' chưa xử lý");
                        Assert.Ignore($"Expect '{expect}' chưa xử lý");
                        break;
                }
            }
            catch (AssertionException ex)
            {
                test.Fail("ASSERT FAIL: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                test.Fail($"EXCEPTION [{ex.GetType().Name}]: {ex.Message}");
                throw;
            }
            finally
            {
                try
                {
                    // Đăng xuất sau mỗi test để reset session giỏ hàng
                    driver.Navigate().GoToUrl(OrderPage.LOGOUT_URL);
                    Thread.Sleep(800);
                }
                catch { }
            }
        }
    }
}