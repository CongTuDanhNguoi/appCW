// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: Program.cs of the Windows Forms version.
// The project links the Models, Services and Data files of the console app,
// so there is only one copy of the rules and of the SQL.
using FestivalApp.Data;
using FestivalApp.Services;

namespace FestivalApp.WinForms
{
    /// <summary>
    /// Windows Forms version of the same system. It builds the same layers as the console app:
    ///   Forms (presentation) -> PersonService (business) -> MySqlPersonRepository (data access)
    /// </summary>
    internal static class Program
    {
        // Change user/password here to match your MySQL server.
        private const string DefaultConnection =
            "server=localhost;port=3306;user=root;password=;database=festival_ops";

        /// <summary>Entry point of the Windows Forms application.</summary>
        [STAThread]
        private static void Main()
        {
            // Standard WinForms start-up: visual styles and screen scaling.
            ApplicationConfiguration.Initialize();

            // The FESTIVAL_DB environment variable can override the connection (useful for testing).
            string connection = Environment.GetEnvironmentVariable("FESTIVAL_DB") ?? DefaultConnection;
            // The same service and repository classes as the console version are reused.
            var service = new PersonService(new MySqlPersonRepository(connection));

            // Runs until the main window is closed.
            Application.Run(new MainForm(service));
        }
    }
}
