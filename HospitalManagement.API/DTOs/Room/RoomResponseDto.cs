using HospitalManagement.API.Enums;

namespace HospitalManagement.API.DTOs.Room
{
    public class RoomResponseDto
    {
        public int Id { get; set; }

        public string RoomNumber { get; set; } = string.Empty;

        public RoomType Type { get; set; }

        public int Floor { get; set; }
        public int Capacity { get; set; }
        public int AvailableBeds { get; set; }

        
        public int TotalBeds { get; set; }

    }
}
