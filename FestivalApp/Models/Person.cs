// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// MODEL (MVC): the common data of every person at the festival.
// File: Person.cs - the parent class of the three roles.
using System.Text.RegularExpressions;

namespace FestivalApp.Models
{
    /// <summary>
    /// Base class for everyone working at the festival.
    /// It is abstract: you can only create a Performer, a Crew member or a Vendor.
    /// </summary>
    public abstract class Person
    {
        // ENCAPSULATION: the fields are private.
        // Other classes must go through the properties below, which check the value first.
        private int personId;
        private string name = "";
        private string telephone = "";
        private string email = "";

        /// <summary>ID given by the database (0 means "not saved yet").</summary>
        public int PersonID
        {
            get { return personId; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("PersonID cannot be negative.");
                personId = value;
            }
        }

        /// <summary>Full name. Required, at most 100 characters.</summary>
        public string Name
        {
            get { return name; }
            set { name = Required(value, "Name", 100); }
        }

        /// <summary>Contact telephone number.</summary>
        public string Telephone
        {
            get { return telephone; }
            set
            {
                string phone = Required(value, "Telephone");

                // Digits, spaces and dashes, optional + at the start, 8 to 15 characters.
                if (!Regex.IsMatch(phone, @"^\+?[0-9 \-]{8,15}$"))
                    throw new ArgumentException("Telephone must contain 8-15 digits.");
                telephone = phone;
            }
        }

        /// <summary>
        /// Email address, stored in lower case so that the same address
        /// typed with capitals is still recognised as a duplicate.
        /// </summary>
        public string Email
        {
            get { return email; }
            set
            {
                string mail = Required(value, "Email", 254).ToLower();

                // Simple format check: something@something.something
                if (!Regex.IsMatch(mail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new ArgumentException("Email format is not valid (example: name@mail.com).");
                email = mail;
            }
        }

        /// <summary>
        /// POLYMORPHISM: every child class must say which role it is.
        /// </summary>
        public abstract string Role { get; }

        /// <summary>
        /// POLYMORPHISM: returns one line of text describing this person.
        /// Child classes override it and add their own fields.
        /// </summary>
        public virtual string GetDetails()
        {
            return $"[{PersonID}] {Name} | {Role} | {Telephone} | {Email}";
        }

        /// <summary>Trims the text and rejects empty or too long values (limits match the database columns).</summary>
        /// <param name="value">Text typed by the user.</param>
        /// <param name="fieldName">Used in the error message.</param>
        /// <param name="maxLength">Size of the database column.</param>
        /// <returns>The trimmed text.</returns>
        protected static string Required(string? value, string fieldName, int maxLength = 100)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} cannot be empty.");
            string clean = value.Trim();
            if (clean.Length > maxLength)
                throw new ArgumentException($"{fieldName} cannot be longer than {maxLength} characters.");
            return clean;
        }

        /// <summary>
        /// Cleans a list of names (genres or categories):
        /// trims spaces, rejects empty items and removes duplicates.
        /// </summary>
        /// <param name="items">Raw names.</param>
        /// <param name="itemName">Used in the error message.</param>
        /// <returns>Trimmed names without duplicates.</returns>
        protected static List<string> CleanList(List<string> items, string itemName)
        {
            // Build a new list, so the caller cannot change ours from outside.
            var result = new List<string>();
            foreach (string item in items)
            {
                string clean = Required(item, itemName, 50);

                // Ignore the same name typed twice (case does not matter).
                if (!result.Contains(clean, StringComparer.OrdinalIgnoreCase))
                    result.Add(clean);
            }
            // The service layer then checks how many different names are left.
            return result;
        }
    }
}
