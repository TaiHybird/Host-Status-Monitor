using System;
using System.Windows.Forms;

namespace HostMonitor
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Chạy Form chính của chúng ta
            Application.Run(new HostMonitorForm());
        }
    }
}