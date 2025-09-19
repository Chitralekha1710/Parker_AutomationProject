using OpenQA.Selenium;

namespace Parker.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver Driver;
        public BasePage(IWebDriver driver) => Driver = driver;
    }
}
