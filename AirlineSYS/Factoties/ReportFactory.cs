using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirlineSYS.Factories
{
    public abstract class ReportFactory
    {
        //Factory Method implementation
        protected abstract Form CreateReport(frmAirlineMainMenu parent);

        //Method to open the report form 
        public void OpenReport(frmAirlineMainMenu parent)
        {
            if (parent == null)
            {
                throw new ArgumentNullException(nameof(parent));
            }

            Form report = CreateReport(parent);
            parent.Hide();
            report.Show();
        }
    }
}