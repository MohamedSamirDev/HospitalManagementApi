namespace HospitalManagement.API.Models
{
    public class NurseSchedule
    {
        public int Id { get; set; }

        // Id الممرضة من جدول Users — string لأنه Identity
        public string NurseId { get; set; } = string.Empty;

        // الغرفة اللي بتشتغل فيها
        public int RoomId { get; set; }

        public int ShiftId { get; set; }

        // التاريخ المحدد — مختلف عن DoctorSchedule اللي بيستخدم DayOfWeek
        // الممرضة بتتعين على تاريخ محدد مش يوم متكرر
        public DateTime Date { get; set; }

        // Navigation Properties
        public Room Room { get; set; } = null!;
        public Shift Shift { get; set; } = null!;

    }
}
