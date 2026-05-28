using HospitalManagement.API.DTOs.MedicalRecord;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionRepository _repo;
        private readonly IMedicalRecordRepository _medicalRecordRepo;

        public PrescriptionsController(
            IPrescriptionRepository repo,
            IMedicalRecordRepository medicalRecordRepo)
        {
            _repo = repo;
            _medicalRecordRepo = medicalRecordRepo;
        }

        // GET: api/prescriptions — Admin + Pharmacist
        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> GetAll()
        {
            var prescriptions = await _repo.GetAllAsync();
            return Ok(prescriptions.Select(p => MapToResponse(p)));
        }

        // GET: api/prescriptions/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var prescription = await _repo.GetByIdAsync(id);
            if (prescription == null) return NotFound();
            return Ok(MapToResponse(prescription));
        }

        // GET: api/prescriptions/patient/3 — وصفات مريض معين
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Doctor},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var prescriptions = await _repo.GetByPatientAsync(patientId);
            return Ok(prescriptions.Select(p => MapToResponse(p)));
        }

        // GET: api/prescriptions/medicalrecord/2
        [HttpGet("medicalrecord/{medicalRecordId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Doctor},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> GetByMedicalRecord(int medicalRecordId)
        {
            var prescriptions = await _repo.GetByMedicalRecordAsync(medicalRecordId);
            return Ok(prescriptions.Select(p => MapToResponse(p)));
        }

        // POST: api/prescriptions — Doctor بس
        [HttpPost]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> Create([FromBody] PrescriptionCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // نجيب الـ MedicalRecord عشان ناخد منه PatientId وDoctorId
            var medRecord = await _medicalRecordRepo.GetByIdAsync(dto.MedicalRecordId);
            if (medRecord == null)
                return NotFound(new { message = "السجل الطبي غير موجود" });

            // بنبني الـ Prescription مع الـ Items دفعة واحدة
            var prescription = new Prescription
            {
                MedicalRecordId = dto.MedicalRecordId,
                PatientId = medRecord.PatientId,
                DoctorId = medRecord.DoctorId,
                Notes = dto.Notes,
                Items = dto.Items.Select(i => new PrescriptionItem
                {
                    MedicineId = i.MedicineId,
                    Dosage = i.Dosage,
                    Duration = i.Duration,
                    Quantity = i.Quantity
                }).ToList()
            };

            var created = await _repo.CreateAsync(prescription);
            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // DELETE: api/prescriptions/5 — Admin + Doctor
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Doctor}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        // ── Helper — MapToResponse ──────────────────
        private static PrescriptionResponseDto MapToResponse(Prescription p) => new()
        {
            Id = p.Id,
            MedicalRecordId = p.MedicalRecordId,
            PatientId = p.PatientId,
            PatientName = p.Patient?.FullName ?? string.Empty,
            DoctorId = p.DoctorId,
            DoctorName = p.Doctor?.FullName ?? string.Empty,
            Date = p.Date,
            Notes = p.Notes,
            Items = p.Items.Select(i => new PrescriptionItemResponseDto
            {
                Id = i.Id,
                MedicineId = i.MedicineId,
                MedicineName = i.Medicine?.Name ?? string.Empty,
                Dosage = i.Dosage,
                Duration = i.Duration,
                Quantity = i.Quantity
            }).ToList()
        };
    }

}
