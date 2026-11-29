using AirlineSYS.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;


namespace AirlineSYS.Tests
{
    [TestClass]
    public class FactoryMethodTests
    {
        //Expose the protected Factory Method for testing
        private class TestRevenueReportFactory : RevenueReportFactory
        {
            public Form CreateReportForTest(frmAirlineMainMenu parent)
            {
                return CreateReport(parent);
            }
        }

        private class TestRouteReportFactory : RouteReportFactory
        {
            public Form CreateReportForTest(frmAirlineMainMenu parent)
            {
                return CreateReport(parent);
            }
        }

        //FM-01
        [STATestMethod]
        public void RevenueReportFactory_CreatesCorrectForm()
        {
            using (frmAirlineMainMenu parent = new frmAirlineMainMenu())
            {
                TestRevenueReportFactory reportFactory = new TestRevenueReportFactory();

                using (Form report = reportFactory.CreateReportForTest(parent))
                {
                    Assert.IsNotNull(report);
                    Assert.IsInstanceOfType(report, typeof(frmYearlyRevenueAnalysis));
                }
            }
        }

        //FM-02
        [STATestMethod]
        public void RouteReportFactory_CreatesCorrectForm()
        {
            using (frmAirlineMainMenu parent = new frmAirlineMainMenu())
            {
                TestRouteReportFactory reportFactory = new TestRouteReportFactory();

                using (Form report = reportFactory.CreateReportForTest(parent))
                {
                    Assert.IsNotNull(report);
                    Assert.IsInstanceOfType(report, typeof(frmYearlyRouteAnalysis));
                }
            }
        }

        //FM-03
        [TestMethod]
        public void RevenueReportFactory_NullParent_ThrowsException()
        {
            ReportFactory reportFactory = new RevenueReportFactory();
            frmAirlineMainMenu parent = null;

            try
            {
                reportFactory.OpenReport(parent);
                Assert.Fail("Expected ArgumentNullException was not thrown.");
            }
            catch (ArgumentNullException)
            {
                //Test passes
            }
        }

        //FM-04
        [TestMethod]
        public void RouteReportFactory_NullParent_ThrowsException()
        {
            ReportFactory reportFactory = new RouteReportFactory();
            frmAirlineMainMenu parent = null;

            try
            {
                reportFactory.OpenReport(parent);
                Assert.Fail("Expected ArgumentNullException was not thrown.");
            }
            catch (ArgumentNullException)
            {
                //Test passes
            }
        }
    }
}
