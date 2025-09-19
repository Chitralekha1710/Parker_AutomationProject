using System;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using Parker.Utils;

namespace Parker.Drivers
{
    public static class DriverFactory
    {
        public static IWebDriver? Driver { get; private set; }

        public static async Task<IWebDriver> InitDriver()
        {
            // Always quit previous driver before starting a new one
            QuitDriver();

            var browser = ConfigReader.Get<string>("browser").ToLower();
            var headless = ConfigReader.Get<bool>("headless");
            var timeout = ConfigReader.Get<int>("timeoutSeconds");

            if (browser == "firefox")
            {
                var options = new FirefoxOptions();

                if (headless)
                {
                    options.AddArgument("--headless=new");
                    options.AddArgument("--window-size=1920,1080");
                }

                options.AddArgument("--disable-blink-features=AutomationControlled");
               // options.AddExcludedArgument("enable-automation");
                options.AddAdditionalOption("useAutomationExtension", false);
             
                options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) " +
                                    "AppleWebKit/537.36 (KHTML, like Gecko) " +
                                    "Chrome/118.0.5993.88 Safari/537.36");

                Driver = new FirefoxDriver(options);

                try
                {
                    Driver.Manage().Cookies.DeleteAllCookies();
                    ((IJavaScriptExecutor)Driver)
                        .ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
                }
                catch { }

                Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(timeout);
                Driver.Manage().Window.Maximize();
            }
            else if (browser == "chrome")
            {
                var options = new ChromeOptions();

                if (headless)
                {
                    options.AddArgument("--headless=new");
                    options.AddArgument("--window-size=1920,1080");
                }

                options.AddArgument("--disable-blink-features=AutomationControlled");
                options.AddExcludedArgument("enable-automation");
                options.AddAdditionalOption("useAutomationExtension", false);
                options.AddArgument("--disable-gpu");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) " +
                                    "AppleWebKit/537.36 (KHTML, like Gecko) " +
                                    "Chrome/118.0.5993.88 Safari/537.36");

                Driver = new ChromeDriver(options);
                var devTools = Driver as IDevTools;
                if (devTools != null)
                {
                    var session = devTools.GetDevToolsSession();
                    var domains = session.GetVersionSpecificDomains<OpenQA.Selenium.DevTools.V139.DevToolsSessionDomains>();

                    await domains.Page.AddScriptToEvaluateOnNewDocument(
                        new OpenQA.Selenium.DevTools.V139.Page.AddScriptToEvaluateOnNewDocumentCommandSettings
                        {
                            Source = @"
                                Object.defineProperty(navigator, 'webdriver', { get: () => undefined });
                                window.chrome = { runtime: {} };
                                Object.defineProperty(navigator, 'languages', { get: () => ['en-US', 'en'] });
                                Object.defineProperty(navigator, 'plugins', { get: () => [1, 2, 3, 4, 5] });
                                Object.defineProperty(navigator, 'platform', { get: () => 'Win32' });
                                Object.defineProperty(navigator, 'hardwareConcurrency', { get: () => 4 });
                                Object.defineProperty(navigator, 'maxTouchPoints', { get: () => 1 });
                            "
                        });
                }


                Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(timeout);
                Driver.Manage().Window.Maximize();
            }
            else
            {
                throw new Exception($"Browser '{browser}' is not supported.");
            }

            return Driver;
        }


        public static void QuitDriver()
        {
            try
            {
                Driver?.Quit();
                Driver?.Dispose();
            }
            catch { }
            finally
            {
                Driver = null;
            }
        }
    }
}
