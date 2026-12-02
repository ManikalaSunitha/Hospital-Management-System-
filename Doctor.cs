
namespace HospitalManagementSystem
{
    public class Doctor : Staff
    {
        public string Specialization { get; set; }

        public Doctor(string name, string staffId,
                       string department, string specialization)
            : base(name, staffId, department)
        {
            Specialization = specialization;
        }

        public override void PerformDuty()
        {
            Console.WriteLine("Duty: Treating patients and diagnosing illnesses.");
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Specialization: {Specialization}");
            PerformDuty();
        }
    }
}
