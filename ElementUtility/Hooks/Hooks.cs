using System;
using System.Threading.Tasks;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using Parker.Drivers;
using Parker.Reports;
using Parker.Utils;
using Reqnroll;


namespace Parker.Hooks
{
    [Binding]
    public sealed class SpecFlowHooks
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _feature;
        private static ExtentTest? _scenario;

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
          
            _extent = ExtentManager.GetExtent();
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            _feature = _extent?.CreateTest<Feature>(featureContext.FeatureInfo.Title);
        }

        [BeforeScenario]
        public async Task BeforeScenario(ScenarioContext scenarioContext)
        {
            await DriverFactory.InitDriver();
            
            var baseUrl = ConfigReader.Get<string>("baseUrl");
            DriverFactory.Driver?.Navigate().GoToUrl(baseUrl);
            _scenario = _feature?.CreateNode<Scenario>(scenarioContext.ScenarioInfo.Title);
        }

        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            var stepInfo = scenarioContext.StepContext.StepInfo;
            var stepType = stepInfo.StepDefinitionType.ToString();

            if (scenarioContext.TestError == null)
            {
               
                switch (stepType)
                {
                    case "Given": _scenario?.CreateNode<Given>(stepInfo.Text); break;
                    case "When": _scenario?.CreateNode<When>(stepInfo.Text); break;
                    case "Then": _scenario?.CreateNode<Then>(stepInfo.Text); break;
                    default: _scenario?.CreateNode<And>(stepInfo.Text); break;
                }
            }
            else
            {
              
                switch (stepType)
                {
                    case "Given": _scenario?.CreateNode<Given>(stepInfo.Text).Fail(scenarioContext.TestError.Message); break;
                    case "When": _scenario?.CreateNode<When>(stepInfo.Text).Fail(scenarioContext.TestError.Message); break;
                    case "Then": _scenario?.CreateNode<Then>(stepInfo.Text).Fail(scenarioContext.TestError.Message); break;
                    default: _scenario?.CreateNode<And>(stepInfo.Text).Fail(scenarioContext.TestError.Message); break;
                }
            }
        }

        [AfterScenario]
        public void AfterScenario()
        {
            DriverFactory.QuitDriver();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            _extent?.Flush(); 
        }
    }
}
