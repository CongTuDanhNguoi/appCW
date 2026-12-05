// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: ConsoleView.cs - the View part of MVC.
// This is the only file of the console app that calls Console.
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
        /// <returns>The chosen menu number.</returns>
        public int ShowMenu()
        {
            // The menu is printed again before every choice.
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
            // ReadNumber repeats until the answer is 1, 2 or 3.
            int choice = ReadNumber("Choose a role (1-3): ", 1, 3);
            if (choice == 1) return "Performer";
            if (choice == 2) return "Crew";
            return "Vendor";
        }

        /// <summary>
        /// Asks for all the fields of a person.
        /// When editing, "current" is the existing record: pressing Enter keeps the old value.
        /// </summary>
        /// <param name="role">Which kind of person to create.</param>
        /// <param name="current">The record being edited, or null when adding.</param>
        /// <returns>A new object filled with the typed values.</returns>
        // The returned object is already format-checked; business rules come later in the service.
        public Person ReadPerson(string role, Person? current = null)
        {
            // Create an empty object of the right type.
            Person person;
            if (role == "Performer") person = new Performer();
            else if (role == "Crew") person = new Crew();
            else person = new Vendor();

            // Editing: keep the same ID, so the existing record is updated.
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
                // "old" is null when adding a new record.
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
                // Typed as F or P to keep data entry short.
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
        /// <param name="people">The records to print, one per line.</param>
        public void ShowPeople(List<Person> people)
        {
            // An empty list gets a clear message instead of a blank screen.
            if (people.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            foreach (Person person in people)
                Console.WriteLine(person.GetDetails());
            Console.WriteLine($"Total: {people.Count} record(s).");
        }

        /// <summary>Prints one line for the controller.</summary>
        public void ShowMessage(string text)
        {
            Console.WriteLine(text);
        }

        /// <summary>Asks a yes/no question. Only "y" or "yes" counts as yes.</summary>
        /// <param name="question">Text shown before (y/n).</param>
        /// <returns>True only for yes.</returns>
        public bool Confirm(string question)
        {
            Console.Write(question + " (y/n): ");
            // Anything other than yes is treated as no, which is the safe choice.
            string answer = ReadLine().Trim().ToLower();
            return answer == "y" || answer == "yes";
        }

        /// <summary>Asks for a PersonID (any positive whole number).</summary>
        public int ReadId()
        {
            return ReadNumber("Enter PersonID: ", 1, int.MaxValue);
        }

        /// <summary>Asks for the search text.</summary>
        public string ReadKeyword()
        {
            Console.Write("Search for (part of a name or email): ");
            return ReadLine();
        }

        /// <summary>Waits for the Enter key.</summary>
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
        /// <param name="label">The question.</param>
        /// <param name="currentValue">Old value when editing, otherwise null.</param>
        /// <param name="assign">Stores the answer in the model.</param>
        private void Ask(string label, string? currentValue, Action<string> assign)
        {
            while (true)
            {
                // Show the old value in brackets when editing.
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
                    // The model property validates the value while it is assigned.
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
        /// <param name="prompt">The question.</param>
        /// <param name="min">Smallest accepted number.</param>
        /// <param name="max">Largest accepted number.</param>
        private int ReadNumber(string prompt, int min, int max)
        {
            while (true)
            {
                // TryParse returns false for letters or huge numbers instead of crashing.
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
            // A dot is the only decimal separator. Commas are refused, because "1,500"
            // could mean 1500 or 1.5 and guessing would save a wrong amount of money.
            const NumberStyles style = NumberStyles.Float & ~NumberStyles.AllowExponent;
            if (decimal.TryParse(text, style, CultureInfo.InvariantCulture, out decimal value))
                return value;
            throw new ArgumentException("Please enter a number without commas, for example 1500 or 12.50.");
        }

        /// <summary>Converts text to a whole number (used for weekly hours).</summary>
        private static int ToInt(string text)
        {
            if (int.TryParse(text, out int value))
                return value;
            throw new ArgumentException("Please enter a whole number.");
        }

        /// <summary>Accepts F, P or the full word, in any letter case.</summary>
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
            // Empty or repeated items are handled later by the model.
            return text.Split(',').ToList();
        }

        /// <summary>A list ["Pop", "Rock"] becomes "Pop, Rock" (null stays null).</summary>
        private static string? JoinList(List<string>? items)
        {
            return items == null ? null : string.Join(", ", items);
        }
    }
}
