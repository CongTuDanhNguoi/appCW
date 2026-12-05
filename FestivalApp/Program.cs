// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
using FestivalApp.Controllers;
using FestivalApp.Data;
using FestivalApp.Services;
using FestivalApp.Views;

namespace FestivalApp
{
    /// <summary>
    /// Starting point. It builds the three layers and connects them:
    ///   View + Controller (presentation) -> PersonService (business) -> MySqlPersonRepository (data access)
    /// </summary>
    public class Program
    {
        // Change user/password here to match your MySQL server.
        // Run databasescheme.sql and sampledata.sql first to create the database.
        private const string DefaultConnection =
            "server=localhost;port=3306;user=root;password=;database=festival_ops";

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // The FESTIVAL_DB environment variable can override the connection (useful for testing).
            string connection = Environment.GetEnvironmentVariable("FESTIVAL_DB") ?? DefaultConnection;

            var repository = new MySqlPersonRepository(connection);
            var service = new PersonService(repository);
            var view = new ConsoleView();
            var controller = new PersonController(view, service);

            controller.Run();
        }
    }
}
