namespace HospitalManagement.API.Models
{
    public class MedicineCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Navigation Property
        public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
    }

}

