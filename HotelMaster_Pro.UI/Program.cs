using HotelMaster_Pro.Common.Utilities;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MainAsync().GetAwaiter().GetResult();
        }
        static async Task MainAsync()
        {
            try
            {
                await Logs.LogInformationAsync("Application starting...");
                Logs.ClearOldLogs();

                while (true)
                {
                    using (var loginForm = new FormLogin())
                    {
                        if (loginForm.ShowDialog() == DialogResult.OK)
                            using (var dashboard = new FormDashboard()) { dashboard.ShowDialog(); }
                        else
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Fatal application error: {ex.Message}");
                MessageBox.Show($"A fatal error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                await Logs.LogInformationAsync("Application ended.");
                await SessionManager.EndSession();
            }
        }
    }
}