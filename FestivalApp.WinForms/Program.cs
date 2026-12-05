// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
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

        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            string connection = Environment.GetEnvironmentVariable("FESTIVAL_DB") ?? DefaultConnection;
            var service = new PersonService(new MySqlPersonRepository(connection));

            Application.Run(new MainForm(service));
        }
    }
}
