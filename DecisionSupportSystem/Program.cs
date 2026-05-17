using System;
using System.Windows.Forms;

namespace DecisionSupportSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Для нових версій .NET (6/7/8)
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаємо нашу головну форму
            Application.Run(new MainForm());
        }
    }
}