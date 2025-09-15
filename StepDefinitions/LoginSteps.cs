using Parker.Drivers;
using Parker.Pages;
using Reqnroll;
using NUnit.Framework;

namespace Parker.StepDefinitions
{
   
        [Binding]
        public class LoginSteps
        {
            private LoginPage _loginPage = null!;
            private HomePage _homePage = null!;

            [BeforeScenario]
            public void Setup()
            {
                DriverFactory.InitDriver();
                _loginPage = new LoginPage();
                _homePage = new HomePage();
            }
            [Given("I open the Parker home page")]
        public void GivenIOpenTheParkerHomePage()
        {
            var url = Utils.ConfigReader.Get<string>("baseUrl");
            DriverFactory.Driver!.Navigate().GoToUrl(url);
        }

        [When("I login with valid credentials")]
        public void WhenILoginWithValidCredentials()
        {
            _loginPage.ClickSignin();
            _loginPage.EnterUsername("Chitra");
            _loginPage.ClickNext();
            _loginPage.EnterPassword("Testing@1234");
            
        }
        [Then("I Click on Sign in")]
        public void ThenIClickOnSignIn()
        {
            _loginPage.ClickLogin();
        }



    }
}
