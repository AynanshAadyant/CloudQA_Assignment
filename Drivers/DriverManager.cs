using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace cloudQA.Drivers
{
    public class DriverManager
    {
        private IWebDriver driver;

        public IWebDriver InitDriver()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            return driver;
        }

        public void QuitDriver()
        {
            driver.Quit();
        }
    }
}
