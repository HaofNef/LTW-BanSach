using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace test_sach
{
    public class Tests
    {
        private IWebDriver driver;
        private string url = "http://localhost:5000/DangNhap"; // Thay URL đúng của trang đăng nhập

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(url);
        }

        [Test]
        public void Test_Valid_Login()
        {
            // Nhập tên đăng nhập
            driver.FindElement(By.Name("TenDN")).SendKeys("admin");

            // Nhập mật khẩu
            driver.FindElement(By.Name("Matkhau")).SendKeys("123456");

            // Nhấn nút "Đăng Nhập"
            driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            // Kiểm tra điều hướng sau khi đăng nhập thành công
            Assert.That(driver.Url.Contains("TrangChu"), "Không chuyển hướng đến trang chủ sau khi đăng nhập thành công.");
        }

        [Test]
        public void Test_Invalid_Login()
        {
            // Nhập sai tài khoản
            driver.FindElement(By.Name("TenDN")).SendKeys("saiuser");

            // Nhập sai mật khẩu
            driver.FindElement(By.Name("Matkhau")).SendKeys("saimatkhau");

            // Nhấn nút "Đăng Nhập"
            driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            // Kiểm tra có thông báo lỗi hay không
            var errorMessage = driver.FindElement(By.CssSelector("p")).Text;
            Assert.That(errorMessage.Contains("Tên đăng nhập hoặc mật khẩu không đúng"), "Không hiển thị thông báo lỗi khi đăng nhập sai.");
        }

        [Test]
        public void Test_Empty_Login()
        {
            // Để trống tài khoản & mật khẩu rồi nhấn đăng nhập
            driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            // Kiểm tra lỗi hiển thị
            var usernameError = driver.FindElement(By.CssSelector("font[color='red']")).Text;
            Assert.That(usernameError.Contains("Tên đăng nhập không được để trống"), "Không hiển thị lỗi khi để trống tên đăng nhập.");
        }

        [Test]
        public void Test_ForgetPassword_Link()
        {
            // Click vào link "Quên mật khẩu?"
            driver.FindElement(By.LinkText("Quên mật khẩu?")).Click();

            // Kiểm tra chuyển hướng đến trang quên mật khẩu
            Assert.That(driver.Url.Contains("QuenMatKhau"), "Không chuyển hướng đúng đến trang quên mật khẩu.");
        }

        [TearDown]
        public void Teardown()
        {
            Thread.Sleep(1000);
            driver.Dispose();
        }
    }
}