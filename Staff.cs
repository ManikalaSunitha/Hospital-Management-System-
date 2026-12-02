
namespace HospitalManagementSystem
{
    public abstract class Staff
    {
        // Private fields (Encapsulation)
        private string name;
        private string staffId;
        private string department;

        // Properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string StaffID
        {
            get { return staffId; }
            set { staffId = value; }
        }

        public string Department
        {
            get { return department; }
            set { department = value; }
        }

        // Constructor
        protected Staff(string name, string staffId, string department)
        {
            Name = name;
            StaffID = staffId;
            Department = department;
        }

        // Abstract method
        public abstract void PerformDuty();

        // Display common details
        public virtual void DisplayDetails()
        {
            Console.WriteLine($"Staff ID: {StaffID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Department: {Department}");
        }
    }
}
