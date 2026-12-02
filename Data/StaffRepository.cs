using System;
using System.IO;
using System.Linq;
using CsvHelper;
using Npgsql;

namespace HospitalManagementSystem.Data
{
    public class StaffRepository
    {
        // 1. ADD STAFF TO POSTGRESQL
        public void AddStaff(Staff staff)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string staffType = staff switch
                {
                    Doctor => "Doctor",
                    Nurse => "Nurse",
                    AdministrativeStaff => "Administrative",
                    _ => throw new ArgumentException("Invalid staff type")
                };

                using var command = new NpgsqlCommand(
                    @"INSERT INTO staff
                    (staff_id, name, department, staff_type)
                    VALUES (@id, @name, @department, @type)",
                    connection, transaction);

                command.Parameters.AddWithValue("@id", staff.StaffID);
                command.Parameters.AddWithValue("@name", staff.Name);
                command.Parameters.AddWithValue("@department", staff.Department);
                command.Parameters.AddWithValue("@type", staffType);

                command.ExecuteNonQuery();

                if (staff is Doctor doctor)
                {
                    InsertDetails(connection, transaction, "doctors",
                        "specialization", doctor.Specialization, staff.StaffID);
                }
                else if (staff is Nurse nurse)
                {
                    InsertDetails(connection, transaction, "nurses",
                        "shift", nurse.Shift, staff.StaffID);
                }
                else if (staff is AdministrativeStaff admin)
                {
                    InsertDetails(connection, transaction, "administrative_staff",
                        "role", admin.Role, staff.StaffID);
                }

                transaction.Commit();

                Console.WriteLine("Staff saved successfully to PostgreSQL!");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // 2. INSERT ADDITIONAL STAFF DETAILS
        private void InsertDetails(
            NpgsqlConnection connection,
            NpgsqlTransaction transaction,
            string table,
            string column,
            string value,
            string staffId)
        {
            string sql = $"INSERT INTO {table} (staff_id, {column}) VALUES (@id, @value)";

            using var command = new NpgsqlCommand(sql, connection, transaction);

            command.Parameters.AddWithValue("@id", staffId);
            command.Parameters.AddWithValue("@value", value);

            command.ExecuteNonQuery();
        }

        // 3. IMPORT STAFF FROM CSV
        public void ImportStaffFromCSV(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("CSV file not found: " + filePath);
                return;
            }

            int imported = 0;
            int skipped = 0;

            using var csv = CsvReader.FromFile(filePath);

            var records = csv.GetRecords<StaffCsvRecord>().ToList();


            foreach (var record in records)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(record.staff_id) ||
                        string.IsNullOrWhiteSpace(record.name) ||
                        string.IsNullOrWhiteSpace(record.department))
                    {
                        Console.WriteLine("Skipped: Missing required information.");
                        skipped++;
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(record.staff_type))
                    {
                        Console.WriteLine($"Skipped {record.staff_id}: Missing staff type.");
                        skipped++;
                        continue;
                    }

                    Staff staff;

                    switch (record.staff_type.Trim().ToLowerInvariant())
                    {
                        case "doctor":

                            if (string.IsNullOrWhiteSpace(record.specialization))
                                throw new Exception("Missing specialization.");

                            staff = new Doctor(
                                record.name,
                                record.staff_id,
                                record.department,
                                record.specialization);

                            break;

                        case "nurse":

                            if (string.IsNullOrWhiteSpace(record.shift))
                                throw new Exception("Missing shift.");

                            staff = new Nurse(
                                record.name,
                                record.staff_id,
                                record.department,
                                record.shift);

                            break;

                        case "administrative":

                            if (string.IsNullOrWhiteSpace(record.role))
                                throw new Exception("Missing role.");

                            staff = new AdministrativeStaff(
                                record.name,
                                record.staff_id,
                                record.department,
                                record.role);

                            break;

                        default:
                            throw new Exception("Invalid staff type.");
                    }

                    AddStaff(staff);
                    imported++;
                }
                catch (PostgresException ex) when (ex.SqlState == "23505")
                {
                    Console.WriteLine($"Skipped duplicate ID: {record.staff_id}");
                    skipped++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Skipped {record.staff_id}: {ex.Message}");
                    skipped++;
                }
            }

            Console.WriteLine("\n========== CSV IMPORT SUMMARY ==========");
            Console.WriteLine("Total imported: " + imported);
            Console.WriteLine("Total skipped: " + skipped);
        }

        // 4. DISPLAY ALL STAFF
        public void DisplayAllStaff()
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            string sql = @"
                SELECT s.staff_id, s.name, s.department, s.staff_type,
                       COALESCE(d.specialization, n.shift, a.role, '') AS extra
                FROM staff s
                LEFT JOIN doctors d ON s.staff_id = d.staff_id
                LEFT JOIN nurses n ON s.staff_id = n.staff_id
                LEFT JOIN administrative_staff a ON s.staff_id = a.staff_id
                ORDER BY s.staff_id";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            Console.WriteLine("\n--- ALL STAFF FROM DATABASE ---");

            while (reader.Read())
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("ID: " + reader["staff_id"]);
                Console.WriteLine("Name: " + reader["name"]);
                Console.WriteLine("Department: " + reader["department"]);
                Console.WriteLine("Type: " + reader["staff_type"]);
                Console.WriteLine("Specialization / Shift / Role: " + reader["extra"]);
            }
        }

        // 5. SEARCH STAFF
        public void SearchStaff(string staffId)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            string sql = @"
                SELECT s.staff_id, s.name, s.department, s.staff_type,
                       COALESCE(d.specialization, n.shift, a.role, '') AS extra
                FROM staff s
                LEFT JOIN doctors d ON s.staff_id = d.staff_id
                LEFT JOIN nurses n ON s.staff_id = n.staff_id
                LEFT JOIN administrative_staff a ON s.staff_id = a.staff_id
                WHERE s.staff_id = @id";

            using var command = new NpgsqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", staffId);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                Console.WriteLine("\n--- STAFF FOUND ---");
                Console.WriteLine("ID: " + reader["staff_id"]);
                Console.WriteLine("Name: " + reader["name"]);
                Console.WriteLine("Department: " + reader["department"]);
                Console.WriteLine("Type: " + reader["staff_type"]);
                Console.WriteLine("Specialization / Shift / Role: " + reader["extra"]);
            }
            else
            {
                Console.WriteLine("Staff not found.");
            }
        }
    }
}
