namespace HospitalManagement.API.Models
{
    public class DoctorSchedule
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public int ShiftId { get; set; }

        // اليوم: Saturday, Sunday, Monday...
        public string DayOfWeek { get; set; } = string.Empty;

        // هل الدكتور متاح في اليوم ده؟
        public bool IsAvailable { get; set; } = true;

        // Navigation Properties
        public Doctor Doctor { get; set; } = null!;
        public Shift Shift { get; set; } = null!;

    }
}
