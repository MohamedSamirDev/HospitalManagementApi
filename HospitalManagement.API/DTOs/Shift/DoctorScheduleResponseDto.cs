namespace HospitalManagement.API.DTOs.Shift
{
    public class DoctorScheduleResponseDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorSpecialty { get; set; } = string.Empty;
        public int ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public string ShiftStartTime { get; set; } = string.Empty;
        public string ShiftEndTime { get; set; } = string.Empty;
        public string DayOfWeek { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }

    }
}
