// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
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

        public string Name
        {
            get { return name; }
            set { name = Required(value, "Name"); }
        }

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

        public string Email
        {
            get { return email; }
            set
            {
                string mail = Required(value, "Email").ToLower();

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

        /// <summary>Trims the text and rejects empty values.</summary>
        protected static string Required(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} cannot be empty.");
            return value.Trim();
        }

        /// <summary>
        /// Cleans a list of names (genres or categories):
        /// trims spaces, rejects empty items and removes duplicates.
        /// </summary>
        protected static List<string> CleanList(List<string> items, string itemName)
        {
            var result = new List<string>();
            foreach (string item in items)
            {
                string clean = Required(item, itemName);

                // Ignore the same name typed twice (case does not matter).
                if (!result.Contains(clean, StringComparer.OrdinalIgnoreCase))
                    result.Add(clean);
            }
            return result;
        }
    }
}
