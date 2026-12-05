// Source: generated with Claude (Anthropic, 2026) - see the report's reference list.
// File: MySqlPersonRepository.cs - the data access layer.
// Tables used: persons (common fields), performers, crew, vendors,
// genres, product_categories and the two link tables.
// See databasescheme.sql for the keys and constraints.
using FestivalApp.Models;
using MySql.Data.MySqlClient;

namespace FestivalApp.Data
{
    /// <summary>
    /// DATA ACCESS LAYER: the only class in the program that contains SQL.
    /// Every value is sent as a parameter (@name, @email...) to prevent SQL injection.
    /// </summary>
    public class MySqlPersonRepository : IPersonRepository
    {
        // Server, user, password and database name, given by Program.
        private readonly string connectionString;

        // One query that reads the common fields plus the fields of all three roles.
        // LEFT JOIN: a performer has no crew row, so those columns are simply NULL.
        private const string SelectSql = @"
            SELECT p.person_id, p.name, p.telephone, p.email, p.role,
                   pf.fee, c.hourly_rate, c.employment_type, c.weekly_hours, v.stall_name
            FROM persons p
            LEFT JOIN performers pf ON pf.person_id = p.person_id
            LEFT JOIN crew c        ON c.person_id  = p.person_id
            LEFT JOIN vendors v     ON v.person_id  = p.person_id";

        /// <summary>Only remembers the connection text; each operation opens its own connection.</summary>
        public MySqlPersonRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // ------------------------------------------------------------------
        // Reading
        // ------------------------------------------------------------------

        /// <summary>Reads everyone (no WHERE filter).</summary>
        public List<Person> GetAll()
        {
            return Query("");
        }

        /// <summary>Reads one person by primary key.</summary>
        public Person? GetById(int id)
        {
            List<Person> found = Query("WHERE p.person_id = @id", ("@id", id));
            return found.FirstOrDefault(); // null when the list is empty
        }

        /// <summary>Partial match on name or email (extension feature).</summary>
        public List<Person> Search(string keyword)
        {
            // LIKE '%abc%' means "contains abc" (partial match).
            return Query("WHERE p.name LIKE @k OR p.email LIKE @k", ("@k", "%" + keyword + "%"));
        }

        /// <summary>Used by the business layer to stop duplicate emails.</summary>
        public bool EmailExists(string email, int excludeId)
        {
            using MySqlConnection conn = Open();
            // excludeId lets a person keep their own email while being edited.
            var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM persons WHERE email = @email AND person_id <> @id", conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@id", excludeId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // ------------------------------------------------------------------
        // Writing
        // ------------------------------------------------------------------

        /// <summary>Inserts the common row first, then the role rows, in one transaction.</summary>
        public void Add(Person person)
        {
            using MySqlConnection conn = Open();

            // A transaction makes several statements "all or nothing":
            // if anything fails before Commit(), MySQL undoes all of them.
            using MySqlTransaction tx = conn.BeginTransaction();

            // Common fields go into the persons table.
            var cmd = new MySqlCommand(
                "INSERT INTO persons (name, telephone, email, role) VALUES (@name, @tel, @email, @role)",
                conn, tx);
            cmd.Parameters.AddWithValue("@name", person.Name);
            cmd.Parameters.AddWithValue("@tel", person.Telephone);
            cmd.Parameters.AddWithValue("@email", person.Email);
            cmd.Parameters.AddWithValue("@role", person.Role);
            cmd.ExecuteNonQuery();

            // The database created the ID (AUTO_INCREMENT); copy it into the object.
            person.PersonID = (int)cmd.LastInsertedId;

            // The role tables need the new ID, so they are written second.
            SaveRoleData(person, conn, tx);
            tx.Commit();
        }

        /// <summary>Updates the common row and the role rows, in one transaction.</summary>
        public void Update(Person person)
        {
            using MySqlConnection conn = Open();
            using MySqlTransaction tx = conn.BeginTransaction();

            Execute(conn, tx,
                "UPDATE persons SET name = @name, telephone = @tel, email = @email WHERE person_id = @id",
                ("@name", person.Name), ("@tel", person.Telephone),
                ("@email", person.Email), ("@id", person.PersonID));

            // The role column is never updated: a record cannot change its role.
            SaveRoleData(person, conn, tx);
            tx.Commit();
        }

        /// <summary>Deletes one person; false means the ID was not found.</summary>
        public bool Delete(int id)
        {
            using MySqlConnection conn = Open();

            // ON DELETE CASCADE in the schema also removes the role row, genres and categories.
            int rows = Execute(conn, null, "DELETE FROM persons WHERE person_id = @id", ("@id", id));
            return rows > 0;
        }

        /// <summary>
        /// Saves the role-specific table (performers / crew / vendors) and the genre or category links.
        /// Used by both Add and Update.
        /// </summary>
        /// <param name="person">Object whose role data is saved.</param>
        /// <param name="conn">Open connection.</param>
        /// <param name="tx">Transaction of the Add or Update.</param>
        private void SaveRoleData(Person person, MySqlConnection conn, MySqlTransaction tx)
        {
            // The type of the object decides which role table is written.
            int id = person.PersonID;

            // "INSERT ... ON DUPLICATE KEY UPDATE" inserts a new row,
            // or updates the row if this person_id is already there.
            if (person is Performer performer)
            {
                Execute(conn, tx,
                    "INSERT INTO performers (person_id, fee) VALUES (@id, @fee) " +
                    "ON DUPLICATE KEY UPDATE fee = @fee",
                    ("@id", id), ("@fee", performer.Fee));

                SaveLinks(conn, tx, id, performer.Genres,
                    "genres", "genre_id", "performer_genres");
            }
            // Crew members have one row and no link table.
            else if (person is Crew crew)
            {
                Execute(conn, tx,
                    "INSERT INTO crew (person_id, hourly_rate, employment_type, weekly_hours) " +
                    "VALUES (@id, @rate, @type, @hours) " +
                    "ON DUPLICATE KEY UPDATE hourly_rate = @rate, employment_type = @type, weekly_hours = @hours",
                    ("@id", id), ("@rate", crew.HourlyRate),
                    ("@type", crew.EmploymentType.ToString()), ("@hours", crew.WeeklyHours));
            }
            // Vendors have a stall row plus their product categories.
            else if (person is Vendor vendor)
            {
                Execute(conn, tx,
                    "INSERT INTO vendors (person_id, stall_name) VALUES (@id, @stall) " +
                    "ON DUPLICATE KEY UPDATE stall_name = @stall",
                    ("@id", id), ("@stall", vendor.StallName));

                SaveLinks(conn, tx, id, vendor.ProductCategories,
                    "product_categories", "category_id", "vendor_categories");
            }
        }

        /// <summary>
        /// Replaces the genres (or categories) linked to one person.
        /// Example: lookupTable = "genres", idColumn = "genre_id", linkTable = "performer_genres".
        /// The table names are fixed in our code, never typed by the user, so joining them is safe.
        /// </summary>
        /// <param name="names">The new genres or categories.</param>
        private void SaveLinks(MySqlConnection conn, MySqlTransaction tx, int personId,
                               List<string> names, string lookupTable, string idColumn, string linkTable)
        {
            // 1. Remove the old links of this person.
            Execute(conn, tx, $"DELETE FROM {linkTable} WHERE person_id = @id", ("@id", personId));

            foreach (string name in names)
            {
                // 2. Add the name to the lookup table if it is new (IGNORE skips duplicates).
                Execute(conn, tx, $"INSERT IGNORE INTO {lookupTable} (name) VALUES (@name)", ("@name", name));

                // 3. Link the person to that name's ID.
                Execute(conn, tx,
                    $"INSERT INTO {linkTable} (person_id, {idColumn}) " +
                    $"SELECT @id, {idColumn} FROM {lookupTable} WHERE name = @name",
                    ("@id", personId), ("@name", name));
            }
        }

        // ------------------------------------------------------------------
        // Small helpers
        // ------------------------------------------------------------------

        /// <summary>Opens a new connection to the database.</summary>
        private MySqlConnection Open()
        {
            // The caller closes the connection with a "using" statement.
            var conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Runs one INSERT / UPDATE / DELETE and returns how many rows it changed.</summary>
        /// <param name="sql">Command with @parameters.</param>
        /// <param name="parameters">Name and value pairs.</param>
        private static int Execute(MySqlConnection conn, MySqlTransaction? tx, string sql,
                                   params (string Name, object Value)[] parameters)
        {
            var cmd = new MySqlCommand(sql, conn, tx);
            // Parameters keep the typed text separate from the SQL command.
            foreach (var p in parameters)
                cmd.Parameters.AddWithValue(p.Name, p.Value);
            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Runs SelectSql with an optional WHERE part and turns every row into a Person object.
        /// </summary>
        /// <param name="whereSql">Optional WHERE clause, written in this class only.</param>
        /// <returns>The matching people, possibly an empty list.</returns>
        private List<Person> Query(string whereSql, params (string Name, object Value)[] parameters)
        {
            // Step 1: read the main rows. Step 2: add the lists.
            var people = new List<Person>();
            using MySqlConnection conn = Open();

            var cmd = new MySqlCommand(SelectSql + " " + whereSql + " ORDER BY p.person_id", conn);
            foreach (var p in parameters)
                cmd.Parameters.AddWithValue(p.Name, p.Value);

            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                // One row of the result is one person.
                while (reader.Read())
                    people.Add(MapRow(reader));
            } // the reader must be closed before we run the next queries

            // Load the lists (genres / categories) for each person.
            foreach (Person person in people)
            {
                // Genres are returned in alphabetical order.
                if (person is Performer performer)
                    performer.Genres = ReadNames(conn, person.PersonID,
                        "SELECT g.name FROM genres g " +
                        "JOIN performer_genres pg ON pg.genre_id = g.genre_id " +
                        "WHERE pg.person_id = @id ORDER BY g.name");

                // Categories are returned in alphabetical order.
                if (person is Vendor vendor)
                    vendor.ProductCategories = ReadNames(conn, person.PersonID,
                        "SELECT pc.name FROM product_categories pc " +
                        "JOIN vendor_categories vc ON vc.category_id = pc.category_id " +
                        "WHERE vc.person_id = @id ORDER BY pc.name");
            }
            return people;
        }

        /// <summary>Creates the right kind of object (Performer, Crew or Vendor) from one row.</summary>
        private static Person MapRow(MySqlDataReader row)
        {
            Person person;
            // The role column says which child class to create.
            string role = row.GetString("role");

            if (role == "Performer")
            {
                person = new Performer { Fee = row.GetDecimal("fee") };
            }
            else if (role == "Crew")
            {
                person = new Crew
                {
                    HourlyRate = row.GetDecimal("hourly_rate"),
                    EmploymentType = Enum.Parse<EmploymentType>(row.GetString("employment_type")),
                    WeeklyHours = row.GetInt32("weekly_hours")
                };
            }
            else
            {
                person = new Vendor { StallName = row.GetString("stall_name") };
            }

            // Common fields, the same for every role.
            person.PersonID = row.GetInt32("person_id");
            person.Name = row.GetString("name");
            person.Telephone = row.GetString("telephone");
            person.Email = row.GetString("email");
            return person;
        }

        /// <summary>Runs a query that returns one column of names for one person.</summary>
        /// <returns>The names, in the order given by the query.</returns>
        private static List<string> ReadNames(MySqlConnection conn, int personId, string sql)
        {
            // Collect the single column into a list.
            var names = new List<string>();
            var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", personId);

            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
                names.Add(reader.GetString(0));
            return names;
        }
    }
}
