
using OpenQA.Selenium;

namespace Parker.Pages
{
    public class LoginPage : BasePage
    {
        // Example locators - update these according to parker.com actual page
        private By SigninButton = By.Id("userMenu");
        private By Username = By.Id("idp-discovery-username");
        private By Next = By.Id("idp-discovery-submit");
        private By passwordInput = By.Id("okta-signin-password");
        private By loginButton = By.Id("okta-signin-submit");

       

        public void GoTo(string url)
        {
            Driver.Navigate().GoToUrl(url);
        }
        public void ClickSignin() => Driver.FindElement(SigninButton).Click();
        public void EnterUsername(string user) => Driver.FindElement(Username).SendKeys(user);
        public void ClickNext() => Driver.FindElement(Next).Click();
        public void EnterPassword(string pass) => Driver.FindElement(passwordInput).SendKeys(pass);
        public void ClickLogin() => Driver.FindElement(loginButton).Click();
    }
}
