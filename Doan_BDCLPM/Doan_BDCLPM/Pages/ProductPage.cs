using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Doan_BDCLPM.Pages
{
    public class ProductPage
    {
        IWebDriver driver;
        WebDriverWait wait;  // FIXED: Added WebDriverWait for proper element handling

        public ProductPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));  // FIXED: Initialize wait
        }

        // ===== LOCATORS =====
        private By txtTenSP = By.Id("TenSP");
        private By txtGiaBan = By.Id("GiaBan");
        private By txtSoluong = By.Id("Soluong");
        private By txtMoTa = By.Id("MoTa");
        private By ddlMaLoai = By.Id("MaLoai");
        private By ddlMaNCC = By.Id("MaNCC");
        private By fileAnhSP = By.Id("AnhSP");
        private By btnTao = By.XPath("//input[@value='Tạo']");

        // NEW: Validation error locators
        private By validationSummary = By.CssSelector(".validation-summary-errors, .text-danger");
        private By fieldLevelError = By.CssSelector(".field-validation-error, span.text-danger");

        // ===== ACTIONS =====
        public void OpenCreatePage()
        {
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/SanPhams/Create");
        }

        public void CreateProduct(string tenSP, string giaBan, string soLuong, string moTa, string anhSP)
        {
            // Nhập tên sản phẩm - FIXED: Using wait
            var elTen = wait.Until(d => d.FindElement(txtTenSP));
            elTen.Clear();
            elTen.SendKeys(tenSP);

            // Nhập giá bán - FIXED: Using wait
            var elGia = wait.Until(d => d.FindElement(txtGiaBan));
            elGia.Clear();
            elGia.SendKeys(giaBan);

            // Nhập số lượng - FIXED: Using wait
            var elSL = wait.Until(d => d.FindElement(txtSoluong));
            elSL.Clear();
            elSL.SendKeys(soLuong);

            // Nhập mô tả - FIXED: Using wait
            var elMoTa = wait.Until(d => d.FindElement(txtMoTa));
            elMoTa.Clear();
            elMoTa.SendKeys(moTa);

            // Chọn loại hàng (option đầu tiên có giá trị)
            try
            {
                var selectLoai = new SelectElement(wait.Until(d => d.FindElement(ddlMaLoai)));
                if (selectLoai.Options.Count > 1)
                    selectLoai.SelectByIndex(1);
            }
            catch { }

            // Chọn nhà cung cấp (option đầu tiên có giá trị)
            try
            {
                var selectNCC = new SelectElement(wait.Until(d => d.FindElement(ddlMaNCC)));
                if (selectNCC.Options.Count > 1)
                    selectNCC.SelectByIndex(1);
            }
            catch { }

            // Upload ảnh nếu có
            if (!string.IsNullOrEmpty(anhSP))
            {
                string fullPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "TestData", "Images", anhSP);
                if (File.Exists(fullPath))
                {
                    driver.FindElement(fileAnhSP).SendKeys(fullPath);
                }
            }

            // Nhấn nút Tạo - FIXED: Using wait
            wait.Until(d => d.FindElement(btnTao)).Click();
        }

        // ===== NEW HELPER METHODS =====

        /// <summary>
        /// Check if there's a validation error displayed on the page
        /// </summary>
        public bool HasValidationError()
        {
            try
            {
                var errors = driver.FindElements(validationSummary);
                if (errors.Any(e => e.Displayed && !string.IsNullOrEmpty(e.Text)))
                    return true;

                var fieldErrors = driver.FindElements(fieldLevelError);
                return fieldErrors.Any(e => e.Displayed && !string.IsNullOrEmpty(e.Text));
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get all validation error messages on the page
        /// </summary>
        public string GetValidationErrors()
        {
            try
            {
                var errors = new List<string>();

                var summaryErrors = driver.FindElements(validationSummary);
                foreach (var error in summaryErrors.Where(e => e.Displayed))
                {
                    errors.Add(error.Text);
                }

                var fieldErrors = driver.FindElements(fieldLevelError);
                foreach (var error in fieldErrors.Where(e => e.Displayed))
                {
                    errors.Add(error.Text);
                }

                return string.Join("; ", errors);
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Check if still on Create page (product was NOT created)
        /// </summary>
        public bool IsStillOnCreatePage()
        {
            return driver.Url.Contains("/Create");
        }

        /// <summary>
        /// Check if redirected to Index page (product was created successfully)
        /// </summary>
        public bool IsProductCreatedSuccessfully()
        {
            try
            {
                wait.Until(d => d.Url.Contains("/SanPhams") && !d.Url.Contains("/Create"));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if a specific field is displayed on the page
        /// </summary>
        public bool IsFieldDisplayed(By locator)
        {
            try
            {
                return wait.Until(d => d.FindElement(locator)).Displayed;
            }
            catch
            {
                return false;
            }
        }
    }
}