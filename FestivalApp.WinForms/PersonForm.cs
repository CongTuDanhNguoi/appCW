// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
using FestivalApp.Models;

namespace FestivalApp.WinForms
{
    /// <summary>
    /// Dialog to add or edit one record. The role-specific fields change with the chosen role.
    /// The model properties check the format of each value; PersonService checks the business rules.
    /// </summary>
    public class PersonForm : Form
    {
        public Person? Result { get; private set; }

        private readonly Person? current;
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
        private readonly NumericUpDown weeklyHours = new() { Minimum = 1, Maximum = 40, Value = 40 };
        // Vendor
        private readonly TextBox stallName = new();
        private readonly TextBox categories = new() { PlaceholderText = "Exactly 3, separated by commas" };

        private readonly TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12), AutoSize = true
        };
        private readonly Dictionary<string, List<Control>> roleRows = new()
        {
            ["Performer"] = new(), ["Crew"] = new(), ["Vendor"] = new()
        };

        public PersonForm(Person? current)
        {
            this.current = current;

            Text = current == null ? "Add a record" : $"Edit record {current.PersonID}";
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));

            role.Items.AddRange(new object[] { "Performer", "Crew", "Vendor" });
            employmentType.Items.AddRange(new object[] { EmploymentType.FullTime, EmploymentType.PartTime });
            employmentType.SelectedIndex = 0;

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

            var save = new Button { Text = "Save", Width = 90, Height = 32 };
            var cancel = new Button { Text = "Cancel", Width = 90, Height = 32, DialogResult = DialogResult.Cancel };
            save.Click += (s, e) => Save();
            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill };
            buttons.Controls.AddRange(new Control[] { cancel, save });
            layout.Controls.Add(buttons, 1, layout.RowCount++);
            AcceptButton = save;
            CancelButton = cancel;
            Controls.Add(layout);

            role.SelectedIndexChanged += (s, e) => ShowRoleFields();
            FillFrom(current);
        }

        private void AddRow(string label, Control box, string? forRole)
        {
            box.Dock = DockStyle.Fill;
            var text = new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left };
            layout.Controls.Add(text, 0, layout.RowCount);
            layout.Controls.Add(box, 1, layout.RowCount);
            layout.RowCount++;
            if (forRole != null)
                roleRows[forRole].AddRange(new[] { text, box });
        }

        private void ShowRoleFields()
        {
            string chosen = role.SelectedItem?.ToString() ?? "";
            foreach (var pair in roleRows)
                foreach (Control c in pair.Value)
                    c.Visible = pair.Key == chosen;
        }

        // Edit: show the current values. The role of an existing record cannot change.
        private void FillFrom(Person? p)
        {
            if (p == null)
            {
                role.SelectedIndex = 0;
                return;
            }

            role.SelectedItem = p.Role;
            role.Enabled = false;
            name.Text = p.Name;
            telephone.Text = p.Telephone;
            email.Text = p.Email;

            if (p is Performer performer)
            {
                fee.Text = performer.Fee.ToString();
                genres.Text = string.Join(", ", performer.Genres);
            }
            else if (p is Crew crew)
            {
                hourlyRate.Text = crew.HourlyRate.ToString();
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
        private void Save()
        {
            try
            {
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

                if (current != null)
                    person.PersonID = current.PersonID;
                person.Name = name.Text;
                person.Telephone = telephone.Text;
                person.Email = email.Text;

                Result = person;
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static decimal ToDecimal(string text, string field)
        {
            if (!decimal.TryParse(text.Trim(), out decimal value))
                throw new ArgumentException($"{field} must be a number.");
            return value;
        }

        private static List<string> SplitList(string text) =>
            text.Split(',').Select(x => x.Trim()).Where(x => x != "").ToList();
    }
}
