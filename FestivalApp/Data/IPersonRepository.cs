// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: IPersonRepository.cs - an example of ABSTRACTION.
// It names the data operations without saying how they are done.
// MySqlPersonRepository is the class that really does them.
using FestivalApp.Models;

namespace FestivalApp.Data
{
    /// <summary>
    /// DATA ACCESS LAYER contract: the list of things we can do with stored people.
    /// The business layer only knows this interface, not MySQL,
    /// so the database could be swapped without changing PersonService.
    /// </summary>
    public interface IPersonRepository
    {
        /// <summary>Saves a new person and fills in its PersonID.</summary>
        void Add(Person person);

        /// <summary>Returns every person, ordered by ID.</summary>
        List<Person> GetAll();

        /// <summary>Returns the person with this ID, or null if there is none.</summary>
        Person? GetById(int id);

        /// <summary>Saves the changes of an existing person.</summary>
        void Update(Person person);

        /// <summary>Deletes a person. Returns false if the ID does not exist.</summary>
        bool Delete(int id);

        /// <summary>Finds people whose name or email contains the keyword.</summary>
        List<Person> Search(string keyword);

        /// <summary>True if another person (not excludeId) already uses this email.</summary>
        bool EmailExists(string email, int excludeId);
    }
}
