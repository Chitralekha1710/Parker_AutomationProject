using NUnit.Framework;
using OpenQA.Selenium;
using Parker.Drivers;
using Parker.Pages;
using Parker.Utils;
using Reqnroll;


namespace Parker.StepDefinitions
{
    [Binding]
    public class ProductSteps
    {
        private IWebDriver _driver => DriverFactory.Driver!;
        private ProductPage _home => new ProductPage(_driver);

       

        [When(@"I hover over the Products menu")]
        public void WhenIHoverOverTheProductsMenu()
        {
            _home.ClickonProducts();
        }
        [When("I click on Category")]
        public void WhenIClickOnCategory()
        {
           
            _home.ClickCategory();
        }

        [Then(@"the (.*) page should be displayed")]
        public void ThenThePageShouldBeDisplayed(string category)
        {
            string actualCategory = _home.GetCategoryText();
             Assert.That(actualCategory, Is.EqualTo(category),
                $"Expected: {category}, but got: {actualCategory}");
        }
    }
}
