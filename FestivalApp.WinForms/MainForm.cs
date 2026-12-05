// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
using FestivalApp.Models;
using FestivalApp.Services;

namespace FestivalApp.WinForms
{
    /// <summary>
    /// Main window: a table of records with buttons for every operation.
    /// It only talks to PersonService; it contains no SQL.
    /// </summary>
    public class MainForm : Form
    {
        private readonly PersonService service;

        private readonly ComboBox roleFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
        private readonly TextBox searchBox = new() { Width = 200, PlaceholderText = "Part of a name or email" };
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

        public MainForm(PersonService service)
        {
            this.service = service;

            Text = "Music Festival Operations";
            Width = 1100;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            roleFilter.Items.AddRange(new object[] { "All roles", "Performer", "Crew", "Vendor" });
            roleFilter.SelectedIndex = 0;
            roleFilter.SelectedIndexChanged += (s, e) => LoadRecords();

            var searchButton = MakeButton("Search", (s, e) => Search());
            searchBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Search(); } };

            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
            toolbar.Controls.AddRange(new Control[]
            {
                MakeButton("Add", (s, e) => AddRecord()),
                MakeButton("Edit", (s, e) => EditRecord()),
                MakeButton("Delete", (s, e) => DeleteRecord()),
                new Label { Text = "Role:", AutoSize = true, Padding = new Padding(16, 6, 0, 0) },
                roleFilter,
                new Label { Text = "Search:", AutoSize = true, Padding = new Padding(16, 6, 0, 0) },
                searchBox,
                searchButton
            });

            grid.Columns.Add("PersonID", "ID");
            grid.Columns.Add("Role", "Role");
            grid.Columns.Add("Name", "Name");
            grid.Columns.Add("Telephone", "Telephone");
            grid.Columns.Add("Email", "Email");
            grid.Columns.Add("Details", "Role details");
            grid.Columns[0].FillWeight = 30;
            grid.Columns[1].FillWeight = 55;
            grid.Columns[5].FillWeight = 260;
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditRecord(); };

            Controls.Add(grid);
            Controls.Add(toolbar);
            Controls.Add(status);

            Load += (s, e) => LoadRecords();
        }

        private static Button MakeButton(string text, EventHandler onClick)
        {
            var button = new Button { Text = text, Width = 80, Height = 30 };
            button.Click += onClick;
            return button;
        }

        // View all records, or view by role when a role is chosen.
        private void LoadRecords()
        {
            Run(() =>
            {
                string role = roleFilter.SelectedItem!.ToString()!;
                Show(role == "All roles" ? service.GetAll() : service.GetByRole(role));
            });
        }

        private void Search()
        {
            if (searchBox.Text.Trim() == "")
            {
                LoadRecords();
                return;
            }
            Run(() => Show(service.Search(searchBox.Text.Trim())));
        }

        private void AddRecord()
        {
            using var dialog = new PersonForm(null);
            while (dialog.ShowDialog(this) == DialogResult.OK)
            {
                // Business rules (duplicate email, 2 genres, 3 categories, hours) are checked by the service.
                if (Run(() => service.Add(dialog.Result!)))
                {
                    status.Text = $"Saved. New PersonID: {dialog.Result!.PersonID}";
                    LoadRecords();
                    return;
                }
                // Not saved: the dialog opens again with the typed values so the user can fix them.
            }
        }

        private void EditRecord()
        {
            Person? current = SelectedPerson();
            if (current == null) return;

            using var dialog = new PersonForm(current);
            while (dialog.ShowDialog(this) == DialogResult.OK)
            {
                if (Run(() => service.Update(dialog.Result!)))
                {
                    status.Text = $"Record {current.PersonID} updated.";
                    LoadRecords();
                    return;
                }
            }
        }

        private void DeleteRecord()
        {
            Person? current = SelectedPerson();
            if (current == null) return;

            var answer = MessageBox.Show(this, current.GetDetails() + "\n\nDelete this record?", "Confirm delete",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                status.Text = "Delete cancelled.";
                return;
            }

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
            if (grid.CurrentRow == null)
            {
                MessageBox.Show(this, "Select a record first.", "No record selected");
                return null;
            }

            int id = (int)grid.CurrentRow.Cells["PersonID"].Value;
            Person? person = null;
            Run(() => person = service.GetById(id));
            if (person == null)
                status.Text = $"No record with PersonID {id}.";
            return person;
        }

        private void Show(List<Person> people)
        {
            grid.Rows.Clear();
            foreach (Person p in people)
                grid.Rows.Add(p.PersonID, p.Role, p.Name, p.Telephone, p.Email, RoleDetails(p));
            status.Text = $"Total: {people.Count} record(s).";
        }

        private static string RoleDetails(Person p) => p switch
        {
            Performer x => $"Fee: {x.Fee:N2} | Genres: {string.Join(", ", x.Genres)}",
            Crew x => $"Rate: {x.HourlyRate:N2}/h | {x.EmploymentType}, {x.WeeklyHours} h/week",
            Vendor x => $"Stall: {x.StallName} | Categories: {string.Join(", ", x.ProductCategories)}",
            _ => ""
        };

        // Runs an action and shows any error in a message box; the program keeps running.
        private bool Run(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }
}
