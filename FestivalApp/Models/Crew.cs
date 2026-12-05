// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
namespace FestivalApp.Models
{
    /// <summary>
    /// Stage, sound, lighting, security staff or volunteers.
    /// INHERITANCE: a Crew member is a Person.
    /// </summary>
    public class Crew : Person
    {
        // Private fields: the only way in is through the checked properties below.
        private decimal hourlyRate;
        private int weeklyHours;

        /// <summary>Pay per hour.</summary>
        public decimal HourlyRate
        {
            get { return hourlyRate; }
            set
            {
                // Money can never be negative, and must fit in the database column.
                if (value < 0)
                    throw new ArgumentException("Hourly rate cannot be negative.");
                if (value > 99999999.99m) // largest value of DECIMAL(10,2)
                    throw new ArgumentException("Hourly rate is too large.");
                hourlyRate = value;
            }
        }

        /// <summary>FullTime or PartTime.</summary>
        public EmploymentType EmploymentType { get; set; }

        /// <summary>
        /// Hours worked each week.
        /// The exact range (25-40 or 1-24) is a business rule, checked in PersonService.
        /// </summary>
        public int WeeklyHours
        {
            get { return weeklyHours; }
            set
            {
                // Zero or negative hours are never valid for any contract.
                if (value <= 0)
                    throw new ArgumentException("Weekly hours must be greater than 0.");
                weeklyHours = value;
            }
        }

        // POLYMORPHISM: overrides the abstract Role from Person.
        public override string Role
        {
            get { return "Crew"; }
        }

        // POLYMORPHISM: adds the crew member's own fields to the base text.
        public override string GetDetails()
        {
            return base.GetDetails() + $" | Rate: {HourlyRate:N2}/h | {EmploymentType}, {WeeklyHours} h/week";
        }
    }
}
