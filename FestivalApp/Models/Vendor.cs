// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
namespace FestivalApp.Models
{
    /// <summary>
    /// A food or merchandise stall.
    /// INHERITANCE: a Vendor is a Person (the contact person of the stall).
    /// </summary>
    public class Vendor : Person
    {
        // Private fields: the only way in is through the checked properties below.
        private string stallName = "";
        private List<string> productCategories = new List<string>();

        /// <summary>Name of the stall, e.g. "Saigon Bites".</summary>
        public string StallName
        {
            get { return stallName; }
            set { stallName = Required(value, "Stall name"); }
        }

        /// <summary>What the stall sells (the business layer checks there are exactly 3).</summary>
        public List<string> ProductCategories
        {
            get { return productCategories; }
            // CleanList trims the names and removes duplicates before storing them.
            set { productCategories = CleanList(value, "Product category"); }
        }

        // POLYMORPHISM: overrides the abstract Role from Person.
        public override string Role
        {
            get { return "Vendor"; }
        }

        // POLYMORPHISM: adds the vendor's own fields to the base text.
        public override string GetDetails()
        {
            return base.GetDetails() + $" | Stall: {StallName} | Categories: {string.Join(", ", ProductCategories)}";
        }
    }
}
