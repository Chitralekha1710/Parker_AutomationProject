using NUnit.Framework;
using Parker.Drivers;
using Parker.Utils;
using Parker.Reports;

namespace Parker.Hooks
{
    [SetUpFixture]
    public class Hooks
    {
        [OneTimeSetUp]
        public void BeforeAllTests()
        {
            ExtentManager.GetExtent();
        }

        [SetUp]
        public void BeforeEachTest()
        {
            DriverFactory.InitDriver();
            var url = ConfigReader.Get<string>("baseUrl");
            DriverFactory.Driver!.Navigate().GoToUrl(url);
        }

        [TearDown]
        public void AfterEachTest()
        {
            DriverFactory.QuitDriver();
        }

        [OneTimeTearDown]
        public void AfterAllTests()
        {
            ExtentManager.GetExtent().Flush();
        }
    }
}
