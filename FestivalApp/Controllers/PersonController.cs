// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
using FestivalApp.Models;
using FestivalApp.Services;
using FestivalApp.Views;

namespace FestivalApp.Controllers
{
    /// <summary>
    /// CONTROLLER (MVC): reacts to the menu choice.
    /// It asks the View for input, calls the Service, and tells the View what to show.
    /// It contains no SQL.
    /// </summary>
    public class PersonController
    {
        private readonly ConsoleView view;
        private readonly PersonService service;

        public PersonController(ConsoleView view, PersonService service)
        {
            this.view = view;
            this.service = service;
        }

        /// <summary>Main loop: show the menu until the user chooses 0.</summary>
        public void Run()
        {
            while (true)
            {
                int choice = view.ShowMenu();
                if (choice == 0)
                {
                    view.ShowMessage("Goodbye!");
                    return;
                }

                try
                {
                    switch (choice)
                    {
                        case 1: Add(); break;
                        case 2: ViewAll(); break;
                        case 3: ViewByRole(); break;
                        case 4: Edit(); break;
                        case 5: Delete(); break;
                        case 6: Search(); break;
                    }
                }
                catch (ArgumentException ex)
                {
                    // A business rule was broken (e.g. duplicate email). Nothing was saved.
                    view.ShowMessage("Not saved: " + ex.Message);
                }
                catch (Exception ex)
                {
                    // Anything else, e.g. the database is offline. The program keeps running.
                    view.ShowMessage("Database error: " + ex.Message);
                }

                view.Pause();
            }
        }

        private void Add()
        {
            string role = view.ReadRole();
            Person person = view.ReadPerson(role);
            service.Add(person);
            view.ShowMessage($"Saved. New PersonID: {person.PersonID}");
        }

        private void ViewAll()
        {
            view.ShowPeople(service.GetAll());
        }

        private void ViewByRole()
        {
            string role = view.ReadRole();
            view.ShowPeople(service.GetByRole(role));
        }

        private void Edit()
        {
            int id = view.ReadId();
            Person? current = service.GetById(id);
            if (current == null)
            {
                view.ShowMessage($"No record with PersonID {id}.");
                return;
            }

            view.ShowMessage("Current: " + current.GetDetails());

            // The role stays the same; only the details change.
            Person updated = view.ReadPerson(current.Role, current);
            service.Update(updated);
            view.ShowMessage("Record updated.");
        }

        private void Delete()
        {
            int id = view.ReadId();
            Person? current = service.GetById(id);
            if (current == null)
            {
                view.ShowMessage($"No record with PersonID {id}.");
                return;
            }

            view.ShowMessage(current.GetDetails());
            if (!view.Confirm("Delete this record?"))
            {
                view.ShowMessage("Delete cancelled.");
                return;
            }

            if (service.Delete(id))
                view.ShowMessage("Record deleted.");
            else
                view.ShowMessage($"No record with PersonID {id}."); // deleted by someone else meanwhile
        }

        private void Search()
        {
            string keyword = view.ReadKeyword();
            view.ShowPeople(service.Search(keyword));
        }
    }
}
