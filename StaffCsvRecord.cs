
using CsvHelper;

namespace HospitalManagementSystem
{
    [CsvRecord]
    public partial class StaffCsvRecord
    {
        public string staff_id { get; set; } = "";
        public string name { get; set; } = "";
        public string department { get; set; } = "";
        public string staff_type { get; set; } = "";
        public string specialization { get; set; } = "";
        public string shift { get; set; } = "";
        public string role { get; set; } = "";
    }
}
