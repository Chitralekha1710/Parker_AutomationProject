using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Parker.Drivers;
using Parker.Utils;

namespace Parker.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver Driver => DriverFactory.Driver!;

        protected IWebElement Find(By locator)
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(ConfigReader.Get<int>("timeoutSeconds")));
            return wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        protected void Click(By locator) => Find(locator).Click();

        protected void Type(By locator, string text)
        {
            var element = Find(locator);
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(By locator) => Find(locator).Text;

        protected bool IsDisplayed(By locator)
        {
            try { return Find(locator).Displayed; }
            catch { return false; }
        }
    }
}
