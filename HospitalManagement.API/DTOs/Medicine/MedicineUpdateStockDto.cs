using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs.Medicine
{
    public class MedicineUpdateStockDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

    }
}
