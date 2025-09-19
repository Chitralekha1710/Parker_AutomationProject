using NUnit.Framework;
using OpenQA.Selenium;
using Parker.Drivers;
using Parker.Pages;
using Parker.Utils;
using Reqnroll;


namespace Parker.StepDefinitions
{
    [Binding]
    public class LoginSteps
    {
        private IWebDriver _driver => DriverFactory.Driver!;
        private ProductPage _product => new ProductPage(_driver);
        private LoginPage _login => new LoginPage(_driver);

        [Given(@"I open the Parker homepage")]
        public void GivenIOpenTheParkerHomepage()
        {
            var baseUrl = ConfigReader.Get<string>("baseUrl");
            DriverFactory.Driver!.Navigate().GoToUrl(baseUrl);
        }

        [When("I navigate to the login page")]
        public void WhenINavigateToTheLoginPage()
        {
            _login.ClickSignin();
        }

        [When("I enter username {string} and password {string}")]
        public void WhenIEnterUsernameAndPassword(string username, string password)
        {

        
            _login.EnterUsername(username);
            _login.ClickNext();
            _login.EnterPassword(password);
        }
        [Then("I click the Sign In button")]
        public void ThenIClickTheSignInButton()
        {
            
            _login.ClickLogin();
        }


    }
}
