using NUnit.Framework;
using cloudQA.Pages;

namespace cloudQA.Tests
{
    public class FormTests : BaseTest
    {
        [Test]
        public void NameFieldTest()
        {
            var page = new AutomationFormPage(driver);
            page.Open();

            page.EnterName("Aynansh");
            Assert.AreEqual("Aynansh", page.GetInputValue("Name"));
        }

        [Test]
        public void EmailFieldTest()
        {
            var page = new AutomationFormPage(driver);
            page.Open();

            page.EnterEmail("test@example.com");
            Assert.AreEqual("test@example.com", page.GetInputValue("Email"));
        }

        [Test]
        public void GenderSelectionTest()
        {
            var page = new AutomationFormPage(driver);
            page.Open();

            page.SelectGender("Male");
            Assert.IsTrue(page.IsGenderSelected("Male"));
        }
    }
}
