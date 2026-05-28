namespace HospitalManagement.API.DTOs.Bed
{
    public class BedResponseDto
    {
        public int Id { get; set; }
        public string BedNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;

    }
}
