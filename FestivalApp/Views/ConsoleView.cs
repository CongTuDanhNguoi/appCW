// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
using System.Globalization;
using FestivalApp.Models;

namespace FestivalApp.Views
{
    /// <summary>
    /// VIEW (MVC): everything the user sees or types goes through this class.
    /// It has no SQL and no business rules; it only reads input and prints output.
    /// </summary>
    public class ConsoleView
    {
        /// <summary>Prints the main menu and returns a valid choice (0-6).</summary>
        public int ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== MUSIC FESTIVAL OPERATIONS =====");
            Console.WriteLine("1. Add a new record");
            Console.WriteLine("2. View all records");
            Console.WriteLine("3. View records by role");
            Console.WriteLine("4. Edit a record");
            Console.WriteLine("5. Delete a record");
            Console.WriteLine("6. Search by name or email");
            Console.WriteLine("0. Exit");
            return ReadNumber("Choose an option (0-6): ", 0, 6);
        }

        /// <summary>Asks for a role and returns "Performer", "Crew" or "Vendor".</summary>
        public string ReadRole()
        {
            Console.WriteLine("1. Performer   2. Crew   3. Vendor");
            int choice = ReadNumber("Choose a role (1-3): ", 1, 3);
            if (choice == 1) return "Performer";
            if (choice == 2) return "Crew";
            return "Vendor";
        }

        /// <summary>
        /// Asks for all the fields of a person.
        /// When editing, "current" is the existing record: pressing Enter keeps the old value.
        /// </summary>
        public Person ReadPerson(string role, Person? current = null)
        {
            // Create an empty object of the right type.
            Person person;
            if (role == "Performer") person = new Performer();
            else if (role == "Crew") person = new Crew();
            else person = new Vendor();

            if (current != null)
            {
                person.PersonID = current.PersonID;
                Console.WriteLine("(Press Enter to keep the value in [brackets].)");
            }

            // Common fields. Ask() repeats the question until the model accepts the value.
            Ask("Name", current?.Name, value => person.Name = value);
            Ask("Telephone", current?.Telephone, value => person.Telephone = value);
            Ask("Email", current?.Email, value => person.Email = value);

            // Role-specific fields.
            if (person is Performer performer)
            {
                var old = current as Performer;
                Ask("Fee", old?.Fee.ToString(CultureInfo.InvariantCulture),
                    value => performer.Fee = ToDecimal(value));
                Ask("Genres (exactly 2, separated by commas)", JoinList(old?.Genres),
                    value => performer.Genres = SplitList(value));
            }
            else if (person is Crew crew)
            {
                var old = current as Crew;
                Ask("Hourly rate", old?.HourlyRate.ToString(CultureInfo.InvariantCulture),
                    value => crew.HourlyRate = ToDecimal(value));
                Ask("Employment type (F = FullTime, P = PartTime)", old?.EmploymentType.ToString(),
                    value => crew.EmploymentType = ToEmploymentType(value));
                Ask("Weekly hours (FullTime 25-40, PartTime 1-24)", old?.WeeklyHours.ToString(),
                    value => crew.WeeklyHours = ToInt(value));
            }
            else if (person is Vendor vendor)
            {
                var old = current as Vendor;
                Ask("Stall name", old?.StallName, value => vendor.StallName = value);
                Ask("Product categories (exactly 3, separated by commas)", JoinList(old?.ProductCategories),
                    value => vendor.ProductCategories = SplitList(value));
            }

            return person;
        }

        /// <summary>
        /// Prints a list of people. GetDetails() is POLYMORPHIC:
        /// each object prints its own role-specific fields.
        /// </summary>
        public void ShowPeople(List<Person> people)
        {
            if (people.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            foreach (Person person in people)
                Console.WriteLine(person.GetDetails());
            Console.WriteLine($"Total: {people.Count} record(s).");
        }

        public void ShowMessage(string text)
        {
            Console.WriteLine(text);
        }

        /// <summary>Asks a yes/no question. Only "y" or "yes" counts as yes.</summary>
        public bool Confirm(string question)
        {
            Console.Write(question + " (y/n): ");
            string answer = ReadLine().Trim().ToLower();
            return answer == "y" || answer == "yes";
        }

        /// <summary>Asks for a PersonID (any positive whole number).</summary>
        public int ReadId()
        {
            return ReadNumber("Enter PersonID: ", 1, int.MaxValue);
        }

        public string ReadKeyword()
        {
            Console.Write("Search for (part of a name or email): ");
            return ReadLine();
        }

        public void Pause()
        {
            Console.Write("Press Enter to continue...");
            ReadLine();
        }

        // ------------------------------------------------------------------
        // Input helpers
        // ------------------------------------------------------------------

        /// <summary>
        /// Shows a question, reads the answer and passes it to "assign".
        /// If assign throws (empty name, wrong email, not a number...),
        /// the error is printed and the question is asked again, so the program never crashes.
        /// </summary>
        private void Ask(string label, string? currentValue, Action<string> assign)
        {
            while (true)
            {
                if (currentValue == null)
                    Console.Write($"{label}: ");
                else
                    Console.Write($"{label} [{currentValue}]: ");

                string input = ReadLine();

                // Editing: an empty answer keeps the current value.
                if (input.Trim() == "" && currentValue != null)
                    input = currentValue;

                try
                {
                    assign(input);
                    return; // value accepted
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("  Invalid: " + ex.Message);
                }
            }
        }

        /// <summary>Keeps asking until the user types a whole number between min and max.</summary>
        private int ReadNumber(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(ReadLine(), out int number) && number >= min && number <= max)
                    return number;
                Console.WriteLine($"  Please enter a number from {min} to {max}.");
            }
        }

        /// <summary>
        /// Reads one line. If the input has ended (for example Ctrl+Z),
        /// the program closes instead of looping forever.
        /// </summary>
        private static string ReadLine()
        {
            string? line = Console.ReadLine();
            if (line == null)
                Environment.Exit(0);
            return line;
        }

        // The converters below throw ArgumentException, which Ask() catches and shows.

        private static decimal ToDecimal(string text)
        {
            // Accept both "12.5" and "12,5".
            if (decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                return value;
            throw new ArgumentException("Please enter a number, for example 1500 or 12.50.");
        }

        private static int ToInt(string text)
        {
            if (int.TryParse(text, out int value))
                return value;
            throw new ArgumentException("Please enter a whole number.");
        }

        private static EmploymentType ToEmploymentType(string text)
        {
            string answer = text.Trim().ToLower();
            if (answer == "f" || answer == "fulltime") return EmploymentType.FullTime;
            if (answer == "p" || answer == "parttime") return EmploymentType.PartTime;
            throw new ArgumentException("Type F for FullTime or P for PartTime.");
        }

        /// <summary>"Pop, Rock" becomes a list ["Pop", "Rock"].</summary>
        private static List<string> SplitList(string text)
        {
            return text.Split(',').ToList();
        }

        /// <summary>A list ["Pop", "Rock"] becomes "Pop, Rock" (null stays null).</summary>
        private static string? JoinList(List<string>? items)
        {
            return items == null ? null : string.Join(", ", items);
        }
    }
}
