using OpenQA.Selenium;

namespace cloudQA.Utilities
{
    public static class ElementHelper
    {
        // Finds <input> by label text (for textboxes)
        public static By InputByLabel(string labelText)
        {
            return By.XPath($"//label[contains(text(), '{labelText}')]/following::input[1]");
        }

        // Finds radio button using its <input value="...">
        public static By RadioByLabel(string labelText)
        {
            // Matches: <input type="radio" value="Male">
            return By.XPath($"//input[@type='radio' and @value='{labelText}']");
        }
    }
}
