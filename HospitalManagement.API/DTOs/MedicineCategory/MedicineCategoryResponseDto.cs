namespace HospitalManagement.API.DTOs.MedicineCategory
{
    public class MedicineCategoryResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int MedicinesCount { get; set; }

    }
}
