using HospitalManagement.API.Enums;

namespace HospitalManagement.API.Models
{
    public class Room
    {
        public int Id { get; set; }

        public string RoomNumber {  get; set; }=string.Empty;

        public RoomType Type { get; set; }

        public int Floor {  get; set; }
        public int Capacity {  get; set; }

        public ICollection<Bed> Beds { get; set; } = new List<Bed>();
    }
}
