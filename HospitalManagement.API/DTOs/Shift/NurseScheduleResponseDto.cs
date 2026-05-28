namespace HospitalManagement.API.DTOs.Shift
{
    public class NurseScheduleResponseDto
    {
        public int Id { get; set; }
        public string NurseId { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public int ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public string ShiftStartTime { get; set; } = string.Empty;
        public string ShiftEndTime { get; set; } = string.Empty;
        public DateTime Date { get; set; }

    }
}
