
namespace HospitalManagementSystem
{
    public class AdministrativeStaff : Staff
    {
        public string Role { get; set; }

        public AdministrativeStaff(string name, string staffId,
                                   string department, string role)
            : base(name, staffId, department)
        {
            Role = role;
        }

        public override void PerformDuty()
        {
            Console.WriteLine("Duty: Managing hospital administration and records.");
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Role: {Role}");
            PerformDuty();
        }
    }
}
