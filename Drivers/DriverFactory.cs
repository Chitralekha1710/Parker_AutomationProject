using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Parker.Utils;

namespace Parker.Drivers
{
    public static class DriverFactory
    {
        public static IWebDriver? Driver { get; private set; }

        public static IWebDriver InitDriver()
        {
            if (Driver != null) return Driver;

            var browser = ConfigReader.Get<string>("browser");
            var headless = ConfigReader.Get<bool>("headless");

            if (browser.ToLower() == "chrome")
            {
                var options = new ChromeOptions();
                if (headless)
                    options.AddArgument("--headless=new");
                options.AddArgument("--start-maximized");

                Driver = new ChromeDriver(options);
            }
            else
            {
                throw new System.Exception($"Browser {browser} not supported yet.");
            }

            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(ConfigReader.Get<int>("timeoutSeconds"));
            return Driver;
        }

        public static void QuitDriver()
        {
            Driver?.Quit();
            Driver = null;
        }
    }
}
