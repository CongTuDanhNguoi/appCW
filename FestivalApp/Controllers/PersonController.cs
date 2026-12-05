// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: PersonController.cs - the Controller part of MVC.
// Flow of every action: View (input) -> Service (rules) -> View (output).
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
        // The two objects the controller coordinates: screen and business rules.
        private readonly ConsoleView view;
        private readonly PersonService service;

        /// <summary>The view and service are passed in (dependency injection).</summary>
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
                // ShowMenu only returns a number from 0 to 6.
                int choice = view.ShowMenu();
                if (choice == 0)
                {
                    view.ShowMessage("Goodbye!");
                    return;
                }

                // One try block protects every menu action, so an error never closes the program.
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

                // Wait, so the user can read the result before the menu appears again.
                view.Pause();
            }
        }

        /// <summary>Menu 1: ask for the role and the fields, then save.</summary>
        private void Add()
        {
            string role = view.ReadRole();
            Person person = view.ReadPerson(role);
            // Throws ArgumentException if a business rule is broken.
            service.Add(person);
            view.ShowMessage($"Saved. New PersonID: {person.PersonID}");
        }

        /// <summary>Menu 2: list everyone.</summary>
        private void ViewAll()
        {
            view.ShowPeople(service.GetAll());
        }

        /// <summary>Menu 3: list only the chosen role.</summary>
        private void ViewByRole()
        {
            string role = view.ReadRole();
            view.ShowPeople(service.GetByRole(role));
        }

        /// <summary>Menu 4: find the record by ID, ask for new values and save them.</summary>
        private void Edit()
        {
            int id = view.ReadId();
            Person? current = service.GetById(id);
            // Unknown ID: tell the user and go back to the menu.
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

        /// <summary>Menu 5: find the record, show it, and delete it only after confirmation.</summary>
        private void Delete()
        {
            int id = view.ReadId();
            Person? current = service.GetById(id);
            if (current == null)
            {
                view.ShowMessage($"No record with PersonID {id}.");
                return;
            }

            // Show what is about to be removed before asking.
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

        /// <summary>Menu 6 (extension): partial search by name or email.</summary>
        private void Search()
        {
            string keyword = view.ReadKeyword();
            view.ShowPeople(service.Search(keyword));
        }
    }
}
