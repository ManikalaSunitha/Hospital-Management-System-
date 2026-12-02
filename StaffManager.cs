
using System;
using System.Collections.Generic;

namespace HospitalManagementSystem
{
    public class StaffManager
    {
        // Data structure to store staff members
        private List<Staff> staffList = new List<Staff>();

        // Add staff member
        public void AddStaff(Staff staff)
        {
            staffList.Add(staff);
            Console.WriteLine("Staff added successfully!");
        }

        // Display all staff members
        public void DisplayAllStaff()
        {
            if (staffList.Count == 0)
            {
                Console.WriteLine("No staff records available.");
                return;
            }

            Console.WriteLine("\n===== ALL STAFF DETAILS =====");

            foreach (Staff staff in staffList)
            {
                Console.WriteLine("----------------------------");
                staff.DisplayDetails();
            }
        }

        // Search staff by ID
        public bool SearchStaff(string staffId)
        {
            foreach (Staff staff in staffList)
            {
                if (staff.StaffID.Equals(
                    staffId, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nStaff Found!");
                    staff.DisplayDetails();
                    return true;
                }
            }

            Console.WriteLine("Staff not found.");
            return false;
        }
    }
}
