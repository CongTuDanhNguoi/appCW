// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
namespace FestivalApp.Models
{
    /// <summary>
    /// An artist or DJ.
    /// INHERITANCE: a Performer is a Person, so it gets Name, Email, etc. for free.
    /// </summary>
    public class Performer : Person
    {
        private decimal fee;
        private List<string> genres = new List<string>();

        /// <summary>Money paid to the performer for the festival.</summary>
        public decimal Fee
        {
            get { return fee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Fee cannot be negative.");
                fee = value;
            }
        }

        /// <summary>Music genres (the business layer checks there are exactly 2).</summary>
        public List<string> Genres
        {
            get { return genres; }
            set { genres = CleanList(value, "Genre"); }
        }

        // POLYMORPHISM: overrides the abstract Role from Person.
        public override string Role
        {
            get { return "Performer"; }
        }

        // POLYMORPHISM: adds the performer's own fields to the base text.
        public override string GetDetails()
        {
            return base.GetDetails() + $" | Fee: {Fee:N2} | Genres: {string.Join(", ", Genres)}";
        }
    }
}
