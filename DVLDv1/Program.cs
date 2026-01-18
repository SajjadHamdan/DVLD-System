using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLDv1
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new frmMain());
            //Application.Run(new frmListApplicationType());
            Application.Run(new frmLogin());
            //Application.Run(new frmAddUpdateLocalDrivingLicesnseApplication());
            //Application.Run(new frmListTestType());
            //Application.Run(new frmListUsers());
            //Application.Run(new frmAddUpdateUser());
            //Application.Run(new frmListPeople());

        }
    }
}
