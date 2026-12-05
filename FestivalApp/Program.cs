// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: Program.cs - connects the layers and starts the console app.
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

        /// <summary>Entry point of the console application.</summary>
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // The FESTIVAL_DB environment variable can override the connection (useful for testing).
            string connection = Environment.GetEnvironmentVariable("FESTIVAL_DB") ?? DefaultConnection;

            // Build the objects from the bottom layer up: each one receives the layer below it.
            var repository = new MySqlPersonRepository(connection);
            var service = new PersonService(repository);
            var view = new ConsoleView();
            var controller = new PersonController(view, service);

            // From here on the controller is in charge until the user chooses Exit.
            controller.Run();
        }
    }
}
