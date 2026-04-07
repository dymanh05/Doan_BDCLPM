using Doan_BDCLPM.Pages;
using Doan_BDCLPM.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using System.Threading;

namespace Doan_BDCLPM.Tests
{
    public class LoginTest
    {
        IWebDriver driver;
        LoginPage loginPage;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
            // Điều hướng trang chủ trước khi chạy test
            driver.Navigate().GoToUrl("https://localhost:44373/");
            loginPage = new LoginPage(driver);
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
            DriverFactory.QuitDriver();
        }

        [Test]
        public void Login_01_DangNhapThanhCong_VoiTkAdmin()
        {
            var data = TestDataHelper.ReadJson("loginData.json");

            loginPage.Login(
                data.validAdmin.email.ToString(),
                data.validAdmin.password.ToString()
            );

            Thread.Sleep(2000); // Đợi redirect sau khi click thành công

            Assert.IsTrue(
                driver.Url.ToLower().Contains("admin"),
                "Login_01 FAILED: Không redirect vào trang Admin mặc dù nhập đúng tài khoản."
            );
        }

        [Test]
        public void Login_02_DangNhapThatBai_SaiMatKhau()
        {
            var data = TestDataHelper.ReadJson("loginData.json");

            loginPage.Login(
                data.invalidPassword.email.ToString(),
                data.invalidPassword.password.ToString()
            );

            Thread.Sleep(2000);

            Assert.IsTrue(
                driver.Url.ToLower().Contains("dangnhap") ||
                driver.PageSource.Contains("sai") ||
                driver.PageSource.Contains("không đúng"),
                "Login_02 FAILED: Sai mật khẩu nhưng không thấy thông báo lỗi hoặc bị redirect."
            );
        }

        [Test]
        public void Login_03_DangNhapThatBai_EmailKhongTonTai()
        {
            var data = TestDataHelper.ReadJson("loginData.json");

            loginPage.Login(
                data.invalidEmail.email.ToString(),
                data.invalidEmail.password.ToString()
            );

            Thread.Sleep(2000);

            Assert.IsTrue(
                driver.Url.ToLower().Contains("dangnhap") ||
                driver.PageSource.Contains("không") ||
                driver.PageSource.Contains("sai"),
                "Login_03 FAILED: Email không tồn tại nhưng không báo lỗi."
            );
        }

        [Test]
        public void Login_04_DangNhapThatBai_TrongEmail()
        {
            var data = TestDataHelper.ReadJson("loginData.json");

            loginPage.Login(
                data.emptyEmail.email.ToString(),
                data.emptyEmail.password.ToString()
            );

            Thread.Sleep(2000);

            Assert.IsTrue(
                driver.Url.ToLower().Contains("dangnhap") ||
                driver.PageSource.Contains("bắt buộc") ||
                driver.PageSource.Contains("không được để trống"),
                "Login_04 FAILED: Email trống nhưng không báo lỗi."
            );
        }

        [Test]
        public void Login_05_DangNhapThatBai_TrongMatKhau()
        {
            var data = TestDataHelper.ReadJson("loginData.json");

            loginPage.Login(
                data.emptyPassword.email.ToString(),
                data.emptyPassword.password.ToString()
            );

            Thread.Sleep(2000);

            Assert.IsTrue(
                driver.Url.ToLower().Contains("dangnhap") ||
                driver.PageSource.Contains("bắt buộc") ||
                driver.PageSource.Contains("không được để trống"),
                "Login_05 FAILED: Mật khẩu trống nhưng không báo lỗi."
            );
        }
    }
}
