using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirlineSYS.Factories
{
    public class RevenueReportFactory : ReportFactory
    {
        //Factory Method implementation for revenue analysis
        protected override Form CreateReport(frmAirlineMainMenu parent)
        {
            return new frmYearlyRevenueAnalysis(parent);
        }
    }
}
