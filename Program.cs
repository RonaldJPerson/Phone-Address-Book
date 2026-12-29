using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_4._2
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
            string loadWarning = Data.Load();
            if (loadWarning != null)
            {
                MessageBox.Show(loadWarning, "Phone Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Application.Run(new PhoneBook());
        }
    }
}
