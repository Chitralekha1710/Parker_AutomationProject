using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;

namespace Parker.Reports
{
    public static class ExtentManager
    {
        private static ExtentReports? _extent;
        private static ExtentSparkReporter? _sparkReporter;
        private static readonly string _reportPath =
            Path.Combine(AppContext.BaseDirectory, "TestResults", $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.html");

        public static ExtentReports GetExtent()
        {
            if (_extent != null) return _extent;

            _sparkReporter = new ExtentSparkReporter(_reportPath);
            _extent = new ExtentReports();
            _extent.AttachReporter(_sparkReporter);

            return _extent;
        }
    }
}
