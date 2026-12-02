
using System;
using System.IO;
using HospitalManagementSystem.Data;

namespace HospitalManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            DatabaseConnection.TestConnection();

            StaffManager manager = new StaffManager();
            StaffRepository repository = new StaffRepository();

            int choice;

            do
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("             STAFF MANAGEMENT");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Doctor");
                Console.WriteLine("2. Add Nurse");
                Console.WriteLine("3. Add Administrative Staff");
                Console.WriteLine("4. Display All Staff");
                Console.WriteLine("5. Search Staff");
                Console.WriteLine("6. Import Staff from CSV");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");

                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Enter a number.");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            AddDoctor(manager, repository);
                            break;

                        case 2:
                            AddNurse(manager, repository);
                            break;

                        case 3:
                            AddAdministrativeStaff(manager, repository);
                            break;

                        case 4:
                            repository.DisplayAllStaff();
                            break;

                        case 5:
                            string searchId = ReadInput("Enter Staff ID: ");
                            repository.SearchStaff(searchId);
                            break;

                        case 6:
                            string csvPath = Path.Combine(
                                Directory.GetCurrentDirectory(),
                                "DataFiles",
                                "hospital_staff_sample_20.csv"
                            );

                            if (File.Exists(csvPath))
                            {
                                repository.ImportStaffFromCSV(csvPath);
                            }
                            else
                            {
                                Console.WriteLine("CSV file not found: " + csvPath);
                            }
                            break;

                        case 0:
                            Console.WriteLine("Exiting Hospital Management System.");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

            } while (choice != 0);
        }

        static void AddDoctor(StaffManager manager, StaffRepository repository)
        {
            Console.WriteLine("\n--- Add Doctor ---");

            string name = ReadInput("Enter Name: ");
            string id = ReadInput("Enter Staff ID: ");
            string department = ReadInput("Enter Department: ");
            string specialization = ReadInput("Enter Specialization: ");

            Doctor doctor = new Doctor(name, id, department, specialization);

            repository.AddStaff(doctor);
            manager.AddStaff(doctor);
        }

        static void AddNurse(StaffManager manager, StaffRepository repository)
        {
            Console.WriteLine("\n--- Add Nurse ---");

            string name = ReadInput("Enter Name: ");
            string id = ReadInput("Enter Staff ID: ");
            string department = ReadInput("Enter Department: ");
            string shift = ReadInput("Enter Shift: ");

            Nurse nurse = new Nurse(name, id, department, shift);

            repository.AddStaff(nurse);
            manager.AddStaff(nurse);
        }

        static void AddAdministrativeStaff(StaffManager manager, StaffRepository repository)
        {
            Console.WriteLine("\n--- Add Administrative Staff ---");

            string name = ReadInput("Enter Name: ");
            string id = ReadInput("Enter Staff ID: ");
            string department = ReadInput("Enter Department: ");
            string role = ReadInput("Enter Role: ");

            AdministrativeStaff admin = new AdministrativeStaff(name, id, department, role);

            repository.AddStaff(admin);
            manager.AddStaff(admin);
        }

        static string ReadInput(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? "";
        }
    }
}
