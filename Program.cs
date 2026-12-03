using System;
using System.Windows.Forms;
using Rizzort.Data;

namespace Rizzort
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Keeps the pixel layout correct on 125% / 150% display scaling.
            Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // An unexpected error shows a message instead of closing the whole app.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
                MessageBox.Show("Something went wrong.\n\n" + e.Exception.Message, "Rizzort",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            try
            {
                // Creates the database and tables on the first run.
                DatabaseHelper.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rizzort could not open its database.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
