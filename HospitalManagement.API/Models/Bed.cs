using HospitalManagement.API.Enums;

namespace HospitalManagement.API.Models
{
    public class Bed
    {
        public int Id { get; set; }

        public string BedNumber { get; set; } = string.Empty;

        public BedStatus Status { get; set; } = BedStatus.Available;

        //FK
        public int RoomId {  get; set; }

        //Navigation Properties
        public Room Room { get; set; } = null!;
    }
}
