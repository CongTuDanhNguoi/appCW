// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
using FestivalApp.Data;
using FestivalApp.Models;

namespace FestivalApp.Services
{
    /// <summary>
    /// BUSINESS LAYER: checks the festival's rules before anything is saved.
    /// It contains no SQL; it asks the repository to read and write data.
    /// A broken rule throws an ArgumentException with a message for the user.
    /// </summary>
    public class PersonService
    {
        private readonly IPersonRepository repository;

        public PersonService(IPersonRepository repository)
        {
            this.repository = repository;
        }

        /// <summary>Checks the rules, then saves a new person.</summary>
        public void Add(Person person)
        {
            Validate(person);
            repository.Add(person);
        }

        public List<Person> GetAll()
        {
            return repository.GetAll();
        }

        /// <summary>Keeps only the people whose Role matches, e.g. "Crew".</summary>
        public List<Person> GetByRole(string role)
        {
            return repository.GetAll()
                             .Where(person => person.Role == role)
                             .ToList();
        }

        public Person? GetById(int id)
        {
            return repository.GetById(id);
        }

        /// <summary>Checks the rules, then saves the changes.</summary>
        public void Update(Person person)
        {
            Validate(person);
            repository.Update(person);
        }

        /// <summary>Returns false when the ID does not exist.</summary>
        public bool Delete(int id)
        {
            return repository.Delete(id);
        }

        /// <summary>Partial search by name or email.</summary>
        public List<Person> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ArgumentException("Please type something to search for.");
            return repository.Search(keyword.Trim());
        }

        /// <summary>
        /// The business rules of the festival.
        /// (Empty names, bad email format and negative numbers are already
        /// stopped by the model properties.)
        /// </summary>
        private void Validate(Person person)
        {
            // Rule 1: the email must not belong to someone else.
            if (repository.EmailExists(person.Email, person.PersonID))
                throw new ArgumentException($"The email {person.Email} is already used by another person.");

            // Rule 2: a performer has exactly 2 genres.
            if (person is Performer performer && performer.Genres.Count != 2)
                throw new ArgumentException("A performer must have exactly 2 different genres.");

            // Rule 3: a vendor has exactly 3 product categories.
            if (person is Vendor vendor && vendor.ProductCategories.Count != 3)
                throw new ArgumentException("A vendor must have exactly 3 different product categories.");

            // Rule 4: weekly hours must fit the type of contract.
            if (person is Crew crew)
            {
                if (crew.EmploymentType == EmploymentType.FullTime &&
                    (crew.WeeklyHours < 25 || crew.WeeklyHours > 40))
                    throw new ArgumentException("Full-time crew must work 25-40 hours per week.");

                if (crew.EmploymentType == EmploymentType.PartTime &&
                    (crew.WeeklyHours < 1 || crew.WeeklyHours > 24))
                    throw new ArgumentException("Part-time crew must work 1-24 hours per week.");
            }
        }
    }
}
