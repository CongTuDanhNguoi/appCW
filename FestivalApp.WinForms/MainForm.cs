// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: MainForm.cs - the main window of the Windows Forms version.
// It offers the same operations as the console menu:
//   Add            -> AddRecord()
//   View all       -> LoadRecords() with "All roles"
//   View by role   -> LoadRecords() with a role chosen
//   Edit           -> EditRecord()
//   Delete         -> DeleteRecord(), with a confirmation box
//   Search         -> Search()
using FestivalApp.Models;
using FestivalApp.Services;

namespace FestivalApp.WinForms
{
    /// <summary>
    /// Main window: a table of records with buttons for every operation.
    /// It only talks to PersonService; it contains no SQL.
    /// </summary>
    // INHERITANCE: MainForm is a Windows Form.
    public class MainForm : Form
    {
        // Business layer used by every button.
        private readonly PersonService service;

        // Controls of the window: role filter, search box, table and status line.
        private readonly ComboBox roleFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
        private readonly TextBox searchBox = new() { Width = 200, PlaceholderText = "Part of a name or email" };
        // The table is read only: changes go through the dialog, where they are checked.
        private readonly DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };
        private readonly Label status = new() { Dock = DockStyle.Bottom, Height = 24, Padding = new Padding(6, 4, 0, 0) };

        /// <summary>Builds the whole window in code (no designer file).</summary>
        public MainForm(PersonService service)
        {
            this.service = service;

            // Window title, size and font.
            Text = "Music Festival Operations";
            // Wide enough to read the role details without scrolling.
            Width = 1100;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            // Choosing a role reloads the table straight away.
            roleFilter.Items.AddRange(new object[] { "All roles", "Performer", "Crew", "Vendor" });
            roleFilter.SelectedIndex = 0;
            roleFilter.SelectedIndexChanged += (s, e) => LoadRecords();

            // Search works with the button or the Enter key.
            var searchButton = MakeButton("Search", (s, e) => Search());
            searchBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Search(); } };

            // Top bar: one button for each operation, then the filter and the search.
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
            toolbar.Controls.AddRange(new Control[]
            {
                // Each button simply calls one method below.
                MakeButton("Add", (s, e) => AddRecord()),
                MakeButton("Edit", (s, e) => EditRecord()),
                MakeButton("Delete", (s, e) => DeleteRecord()),
                // Filter by role.
                new Label { Text = "Role:", AutoSize = true, Padding = new Padding(16, 6, 0, 0) },
                roleFilter,
                // Partial search (extension feature).
                new Label { Text = "Search:", AutoSize = true, Padding = new Padding(16, 6, 0, 0) },
                searchBox,
                searchButton
            });

            // Columns of the table. The last one holds the role-specific fields.
            grid.Columns.Add("PersonID", "ID");
            grid.Columns.Add("Role", "Role");
            grid.Columns.Add("Name", "Name");
            grid.Columns.Add("Telephone", "Telephone");
            grid.Columns.Add("Email", "Email");
            grid.Columns.Add("Details", "Role details");
            // Give narrow columns less width and the details column more.
            grid.Columns[0].FillWeight = 30;
            grid.Columns[1].FillWeight = 55;
            grid.Columns[5].FillWeight = 260;
            // Double-clicking a row is a shortcut for Edit.
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditRecord(); };

            // The fill control is added first so the docked bars do not cover it.
            Controls.Add(grid);
            Controls.Add(toolbar);
            Controls.Add(status);

            // Read the database once the window is shown.
            Load += (s, e) => LoadRecords();
        }

        /// <summary>Creates a toolbar button with the same size and a click action.</summary>
        /// <param name="text">Caption of the button.</param>
        /// <param name="onClick">Runs when it is clicked.</param>
        private static Button MakeButton(string text, EventHandler onClick)
        {
            var button = new Button { Text = text, Width = 80, Height = 30 };
            button.Click += onClick;
            return button;
        }

        // View all records, or view by role when a role is chosen.
        // Called at start-up and after every change.
        private void LoadRecords()
        {
            Run(() =>
            {
                // The selected text is the same as the Role property of the models.
                string role = roleFilter.SelectedItem!.ToString()!;
                Show(role == "All roles" ? service.GetAll() : service.GetByRole(role));
            });
        }

        /// <summary>Partial search; an empty box shows the normal list again.</summary>
        private void Search()
        {
            // Nothing typed: there is nothing to search for.
            if (searchBox.Text.Trim() == "")
            {
                LoadRecords();
                return;
            }
            Run(() => Show(service.Search(searchBox.Text.Trim())));
        }

        /// <summary>Opens an empty dialog and saves the result.</summary>
        private void AddRecord()
        {
            // "using" releases the dialog when the method ends.
            using var dialog = new PersonForm(null);
            while (dialog.ShowDialog(this) == DialogResult.OK)
            {
                // Business rules (duplicate email, 2 genres, 3 categories, hours) are checked by the service.
                if (Run(() => service.Add(dialog.Result!)))
                {
                    // Report the new ID given by the database.
                    status.Text = $"Saved. New PersonID: {dialog.Result!.PersonID}";
                    LoadRecords();
                    return;
                }
                // Not saved: the dialog opens again with the typed values so the user can fix them.
            }
        }

        /// <summary>Opens the dialog filled with the selected record.</summary>
        private void EditRecord()
        {
            Person? current = SelectedPerson();
            // Nothing selected, or the record no longer exists.
            if (current == null) return;

            // The dialog starts with the values read from the database.
            using var dialog = new PersonForm(current);
            while (dialog.ShowDialog(this) == DialogResult.OK)
            {
                // Close the loop only when the change was really saved.
                if (Run(() => service.Update(dialog.Result!)))
                {
                    status.Text = $"Record {current.PersonID} updated.";
                    LoadRecords();
                    return;
                }
            }
        }

        /// <summary>Deletes the selected record after a Yes/No confirmation.</summary>
        private void DeleteRecord()
        {
            Person? current = SelectedPerson();
            if (current == null) return;

            // "No" is the default button, so pressing Enter by accident deletes nothing.
            var answer = MessageBox.Show(this, current.GetDetails() + "\n\nDelete this record?", "Confirm delete",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            // Only an explicit Yes deletes.
            if (answer != DialogResult.Yes)
            {
                status.Text = "Delete cancelled.";
                return;
            }

            // The table is reloaded so it always matches the database.
            Run(() =>
            {
                status.Text = service.Delete(current.PersonID)
                    ? "Record deleted."
                    : $"No record with PersonID {current.PersonID}.";
                LoadRecords();
            });
        }

        // Reads the selected row again from the database, so the latest values are edited.
        private Person? SelectedPerson()
        {
            // The table may be empty.
            if (grid.CurrentRow == null)
            {
                MessageBox.Show(this, "Select a record first.", "No record selected");
                return null;
            }

            // The ID column identifies the record in the database.
            int id = (int)grid.CurrentRow.Cells["PersonID"].Value;
            // Run() shows any database error for us.
            Person? person = null;
            Run(() => person = service.GetById(id));
            if (person == null)
                status.Text = $"No record with PersonID {id}.";
            return person;
        }

        /// <summary>Fills the table and shows how many records there are.</summary>
        /// <param name="people">Records to display.</param>
        private void Show(List<Person> people)
        {
            // Remove the old rows before adding the new ones.
            grid.Rows.Clear();
            foreach (Person p in people)
                grid.Rows.Add(p.PersonID, p.Role, p.Name, p.Telephone, p.Email, RoleDetails(p));
            status.Text = $"Total: {people.Count} record(s).";
        }

        /// <summary>Text of the details column, chosen by the type of the object.</summary>
        private static string RoleDetails(Person p) => p switch
        {
            // N2 shows money with two decimal places.
            Performer x => $"Fee: {x.Fee:N2} | Genres: {string.Join(", ", x.Genres)}",
            Crew x => $"Rate: {x.HourlyRate:N2}/h | {x.EmploymentType}, {x.WeeklyHours} h/week",
            Vendor x => $"Stall: {x.StallName} | Categories: {string.Join(", ", x.ProductCategories)}",
            _ => ""
        };

        // Runs an action and shows any error in a message box; the program keeps running.
        // Returns true when the action finished without an error.
        private bool Run(Action action)
        {
            try
            {
                action();
                return true;
            }
            // A broken rule is the user's input: show a warning.
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            // Anything else is usually the database being unavailable.
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }
}
