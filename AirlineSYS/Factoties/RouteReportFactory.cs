using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirlineSYS.Factories
{
    public class RouteReportFactory : ReportFactory
    {
        //Factory Method implementation for route analysis
        protected override Form CreateReport(frmAirlineMainMenu parent)
        {
            return new frmYearlyRouteAnalysis(parent);
        }
    }
}