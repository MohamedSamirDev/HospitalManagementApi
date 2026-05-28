namespace HospitalManagement.API.Models
{
    public class Shift
    {
        public int Id { get; set; }

        //  صباحي، مسائي، ليلي
        public string Name { get; set; } = string.Empty;

        // وقت البداية 
        public TimeSpan StartTime { get; set; }

        // وقت النهاية 
        public TimeSpan EndTime { get; set; }

        // Navigation Properties
        public ICollection<DoctorSchedule> DoctorSchedules { get; set; }
            = new List<DoctorSchedule>();
        public ICollection<NurseSchedule> NurseSchedules { get; set; }
            = new List<NurseSchedule>();
    }

}
