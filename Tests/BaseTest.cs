using NUnit.Framework;
using OpenQA.Selenium;
using cloudQA.Drivers;

namespace cloudQA.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        private DriverManager driverManager;

        [SetUp]
        public void Setup()
        {
            driverManager = new DriverManager();
            driver = driverManager.InitDriver();
        }

        [TearDown]
        public void TearDown()
        {
            driverManager.QuitDriver();
        }
    }
}
