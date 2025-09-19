using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;

namespace Parker.Pages
{
    public class ProductPage : BasePage
    {
        private By productsMenu = By.XPath("//a[contains(.,'Products')]");
        private By loginLink = By.XPath("//a[contains(.,'Sign in') or contains(.,'Login') or contains(.,'Sign In')]");
        private By categoryLink = By.XPath("//ul[@class='category_filter_productFilterBlockSelectionList__x044N']//*[text()='Fittings and Quick Couplings']");
        private By ProductLink = By.XPath("//h1[text()='Fittings and Quick Couplings']");
        public ProductPage(IWebDriver driver) : base(driver) { }

       
        public void ClickonProducts()
        {
            Driver.FindElement(productsMenu).Click();
        }

        // Click a category link by visible text
        public void ClickCategory()
        {
           
            Driver.FindElement(categoryLink).Click();
        }

        public string GetCategoryText()
        {
            return Driver.FindElement(ProductLink).Text.Trim();
        }
      
    }
}
