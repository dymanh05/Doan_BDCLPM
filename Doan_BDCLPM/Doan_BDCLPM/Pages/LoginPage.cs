using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Doan_BDCLPM.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public const string URL = "https://localhost:44373/User/Dangnhap";

        private By txtEmail = By.Name("userMail");
        private By txtPassword = By.Name("password");
        private By btnLogin = By.XPath("//input[@value='Đăng nhập']");
        private By lblError = By.CssSelector(".text-danger, .alert-danger, [class*='error']");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void GoTo()
        {
            driver.Navigate().GoToUrl(URL);
            wait.Until(ExpectedConditions.ElementIsVisible(txtEmail));
        }

        public void Login(string email, string password)
        {
            GoTo();
            driver.FindElement(txtEmail).Clear();
            driver.FindElement(txtEmail).SendKeys(email);
            driver.FindElement(txtPassword).Clear();
            driver.FindElement(txtPassword).SendKeys(password);
            driver.FindElement(btnLogin).Click();
        }

        public void LoginAndWait(string email, string password)
        {
            Login(email, password);
            wait.Until(d => !d.Url.ToLower().Contains("dangnhap"));
        }

        public void LoginAsUser() => LoginAndWait("nguyenvana@gmail.com", "123456");
        public void LoginAsAdmin() => LoginAndWait("mh@gmail.com", "123456");

        public bool IsLoginError()
        {
            try { return driver.FindElement(lblError).Displayed; }
            catch { return false; }
        }
    }
}