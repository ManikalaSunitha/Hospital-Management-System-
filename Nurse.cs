
namespace HospitalManagementSystem
{
    public class Nurse : Staff
    {
        public string Shift { get; set; }

        public Nurse(string name, string staffId,
                     string department, string shift)
            : base(name, staffId, department)
        {
            Shift = shift;
        }

        public override void PerformDuty()
        {
            Console.WriteLine("Duty: Providing patient care and monitoring health.");
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Shift: {Shift}");
            PerformDuty();
        }
    }
}
