// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: PersonForm.cs - the input dialog of the Windows Forms version.
// The form is built in code. One dialog serves both Add and Edit,
// and shows only the inputs that belong to the chosen role.
using System.Globalization;
using FestivalApp.Models;

namespace FestivalApp.WinForms
{
    /// <summary>
    /// Dialog to add or edit one record. The role-specific fields change with the chosen role.
    /// The model properties check the format of each value; PersonService checks the business rules.
    /// </summary>
    // INHERITANCE: PersonForm is also a Windows Form.
    public class PersonForm : Form
    {
        /// <summary>The object built from the inputs; set only when Save succeeds.</summary>
        public Person? Result { get; private set; }

        // Null when adding, the existing record when editing.
        private readonly Person? current;
        // Inputs shared by all roles.
        private readonly ComboBox role = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox name = new();
        private readonly TextBox telephone = new();
        private readonly TextBox email = new();

        // Performer
        private readonly TextBox fee = new();
        private readonly TextBox genres = new() { PlaceholderText = "Exactly 2, separated by commas" };
        // Crew
        private readonly TextBox hourlyRate = new();
        private readonly ComboBox employmentType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        // A number box cannot contain letters; the exact range is checked by the service.
        private readonly NumericUpDown weeklyHours = new() { Minimum = 1, Maximum = 40, Value = 40 };
        // Vendor
        private readonly TextBox stallName = new();
        private readonly TextBox categories = new() { PlaceholderText = "Exactly 3, separated by commas" };

        // Two columns: the label on the left and the input on the right.
        private readonly TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12), AutoSize = true
        };
        // Remembers which rows belong to which role, to show or hide them.
        private readonly Dictionary<string, List<Control>> roleRows = new()
        {
            ["Performer"] = new(), ["Crew"] = new(), ["Vendor"] = new()
        };

        /// <summary>Builds the dialog. Pass null to add a new record.</summary>
        /// <param name="current">Record to edit, or null.</param>
        public PersonForm(Person? current)
        {
            this.current = current;

            // Window settings: fixed size that grows with its content, centred on the main window.
            Text = current == null ? "Add a record" : $"Edit record {current.PersonID}";
            // Same font as the main window.
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            // Fixed column widths keep the labels and boxes aligned.
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));

            // Drop-down lists stop the user typing an unknown role or contract type.
            role.Items.AddRange(new object[] { "Performer", "Crew", "Vendor" });
            // The list holds the enum values themselves.
            employmentType.Items.AddRange(new object[] { EmploymentType.FullTime, EmploymentType.PartTime });
            employmentType.SelectedIndex = 0;

            // Common rows first (null = visible for every role), then the role rows.
            AddRow("Role", role, null);
            AddRow("Name", name, null);
            AddRow("Telephone", telephone, null);
            AddRow("Email", email, null);
            AddRow("Fee", fee, "Performer");
            AddRow("Genres", genres, "Performer");
            AddRow("Hourly rate", hourlyRate, "Crew");
            AddRow("Employment type", employmentType, "Crew");
            AddRow("Weekly hours", weeklyHours, "Crew");
            AddRow("Stall name", stallName, "Vendor");
            AddRow("Categories", categories, "Vendor");

            // Save validates the inputs; Cancel closes the dialog without changes.
            var save = new Button { Text = "Save", Width = 90, Height = 32 };
            var cancel = new Button { Text = "Cancel", Width = 90, Height = 32, DialogResult = DialogResult.Cancel };
            save.Click += (s, e) => Save();
            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill };
            buttons.Controls.AddRange(new Control[] { cancel, save });
            // The buttons go in the last row.
            layout.Controls.Add(buttons, 1, layout.RowCount++);
            // Enter means Save and Escape means Cancel.
            AcceptButton = save;
            CancelButton = cancel;
            Controls.Add(layout);

            // Changing the role changes which fields are visible.
            role.SelectedIndexChanged += (s, e) => ShowRoleFields();
            // Must be last: it selects a role, which hides the other rows.
            FillFrom(current);
        }

        /// <summary>Adds one label and input to the layout.</summary>
        /// <param name="label">Text on the left.</param>
        /// <param name="box">Input on the right.</param>
        /// <param name="forRole">Role that owns the row, or null for all roles.</param>
        private void AddRow(string label, Control box, string? forRole)
        {
            box.Dock = DockStyle.Fill;
            // The label and its input share one row.
            var text = new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left };
            layout.Controls.Add(text, 0, layout.RowCount);
            layout.Controls.Add(box, 1, layout.RowCount);
            layout.RowCount++;
            // Remember role rows so they can be hidden later.
            if (forRole != null)
                roleRows[forRole].AddRange(new[] { text, box });
        }

        /// <summary>Shows only the fields of the chosen role.</summary>
        private void ShowRoleFields()
        {
            string chosen = role.SelectedItem?.ToString() ?? "";
            // Visible only when the group matches the chosen role.
            foreach (var pair in roleRows)
                foreach (Control c in pair.Value)
                    c.Visible = pair.Key == chosen;
        }

        // Edit: show the current values. The role of an existing record cannot change.
        private void FillFrom(Person? p)
        {
            // New record: start with the first role.
            if (p == null)
            {
                role.SelectedIndex = 0;
                return;
            }

            // Existing record: lock the role and copy the common fields.
            role.SelectedItem = p.Role;
            role.Enabled = false;
            name.Text = p.Name;
            telephone.Text = p.Telephone;
            email.Text = p.Email;

            // Then copy the fields that only this role has.
            if (p is Performer performer)
            {
                fee.Text = performer.Fee.ToString(CultureInfo.InvariantCulture);
                genres.Text = string.Join(", ", performer.Genres);
            }
            else if (p is Crew crew)
            {
                hourlyRate.Text = crew.HourlyRate.ToString(CultureInfo.InvariantCulture);
                employmentType.SelectedItem = crew.EmploymentType;
                weeklyHours.Value = crew.WeeklyHours;
            }
            else if (p is Vendor vendor)
            {
                stallName.Text = vendor.StallName;
                categories.Text = string.Join(", ", vendor.ProductCategories);
            }
        }

        // Builds the model from the inputs. A wrong value is reported and the dialog stays open.
        // This method does not touch the database; MainForm does that afterwards.
        private void Save()
        {
            try
            {
                // Create the child class that matches the role; its properties validate the values.
                Person person = role.SelectedItem!.ToString() switch
                {
                    "Performer" => new Performer { Fee = ToDecimal(fee.Text, "Fee"), Genres = SplitList(genres.Text) },
                    "Crew" => new Crew
                    {
                        HourlyRate = ToDecimal(hourlyRate.Text, "Hourly rate"),
                        EmploymentType = (EmploymentType)employmentType.SelectedItem!,
                        WeeklyHours = (int)weeklyHours.Value
                    },
                    _ => new Vendor { StallName = stallName.Text, ProductCategories = SplitList(categories.Text) }
                };

                // Keep the ID when editing, so the service updates instead of adding.
                if (current != null)
                    person.PersonID = current.PersonID;
                person.Name = name.Text;
                person.Telephone = telephone.Text;
                person.Email = email.Text;

                // Every value was accepted: hand the object back to the main window.
                Result = person;
                DialogResult = DialogResult.OK;
            }
            // DialogResult is not set, so the typed values are kept.
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Converts the text of a money box into a number.</summary>
        /// <param name="text">What the user typed.</param>
        /// <param name="field">Used in the error message.</param>
        /// <exception cref="ArgumentException">The text is not a valid number.</exception>
        private static decimal ToDecimal(string text, string field)
        {
            // Same rule as the console app: a dot for decimals and no commas,
            // so the result does not depend on the Windows region settings.
            const NumberStyles style = NumberStyles.Float & ~NumberStyles.AllowExponent;
            if (!decimal.TryParse(text, style, CultureInfo.InvariantCulture, out decimal value))
                throw new ArgumentException($"{field} must be a number without commas, for example 1500 or 12.50.");
            return value;
        }

        /// <summary>Splits "Pop, Rock" into two names and drops empty items.</summary>
        private static List<string> SplitList(string text) =>
            text.Split(',').Select(x => x.Trim()).Where(x => x != "").ToList();
    }
}
