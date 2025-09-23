using System;
using OpenQA.Selenium;
using Parker.Drivers;
using Parker.Pages;
using Reqnroll;

namespace Parker.StepDefinitions
{
    [Binding]
    public class ProductDeatilsStepDefinitions
    {
        private IWebDriver _driver => DriverFactory.Driver!;
        private ProductDetailPage _productDetailPage => new ProductDetailPage(_driver);


        [When("I select category")]
        public void WhenISelectCategory()
        {
            _productDetailPage.ClickFlareFittings();
        }

        [When("I select subcategory")]
        public void WhenISelectSubcategory()
        {
            _productDetailPage.ClickOnecategoryFlareFittings();
        }

       
        [When("I select product from the listing")]
        public void WhenISelectProductFromTheListing()
        {
            _productDetailPage.ClickInLineFittings();
        }

        [Then("I should be redirected to the page")]
        public void ThenIShouldBeRedirectedToThePage()
        {
            _productDetailPage.ClickWhereToBuy();
        }

       
    }
}
