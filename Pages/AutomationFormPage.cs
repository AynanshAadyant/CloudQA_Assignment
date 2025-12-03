using OpenQA.Selenium;
using cloudQA.Utilities;

namespace cloudQA.Pages
{
    public class AutomationFormPage : BasePage
    {
        private const string Url = "https://app.cloudqa.io/home/AutomationPracticeForm";

        public AutomationFormPage(IWebDriver driver) : base(driver) {}

        public void Open()
        {
            driver.Navigate().GoToUrl(Url);
        }

        public void EnterName(string name)
        {
            var field = WaitForVisible(ElementHelper.InputByLabel("Name"));
            field.Clear();
            field.SendKeys(name);
        }

        public void EnterEmail(string email)
        {
            var field = WaitForVisible(ElementHelper.InputByLabel("Email"));
            field.Clear();
            field.SendKeys(email);
        }

        public void SelectGender(string gender)
        {
            var radio = WaitForVisible(ElementHelper.RadioByLabel(gender));
            radio.Click();
        }

        public string GetInputValue(string label)
        {
            return WaitForVisible(ElementHelper.InputByLabel(label))!
                    .GetAttribute("value");
        }

        public bool IsGenderSelected(string gender)
        {
            return driver.FindElement(ElementHelper.RadioByLabel(gender)).Selected;
        }
    }
}
