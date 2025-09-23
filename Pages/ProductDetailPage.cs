using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace Parker.Pages
{
    public class ProductDetailPage : BasePage
    {
        private By FlareFittings = By.XPath("//li[@class='category_list_categorypruductitemgrid__eqhm2' and contains(., 'Flare Fittings')]");
        private By OnecategoryFlareFittings = By.XPath("//li[@class='category_list_categorypruductitemgrid__eqhm2' and contains(., '37° Flare Fittings')]");
        private By InLineFittings = By.XPath("//div[@class='product_list_productListItemContentRight__3XwsD' and contains(.,'137')]");
        private By WheretoBuy = By.XPath("//*[@title='Where to Buy']");
        public ProductDetailPage(IWebDriver driver) : base(driver) { }


        public void ClickFlareFittings()
        {
            Thread.Sleep(2000);
            var element = Driver.FindElement(FlareFittings);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
 Thread.Sleep(2000);
            element.Click();
        }
        public void ClickOnecategoryFlareFittings()
        {
            Thread.Sleep(2000);
            var element = Driver.FindElement(OnecategoryFlareFittings);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
            Thread.Sleep(2000);
            element.Click();
        }
        public void ClickInLineFittings()
        {
            Thread.Sleep(2000);
            var element = Driver.FindElement(InLineFittings);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
           Thread.Sleep(2000);
            element.Click();
        }
        public void ClickWhereToBuy()
        {
            Driver.FindElement(WheretoBuy).Click();
        }

    }
}