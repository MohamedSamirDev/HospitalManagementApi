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
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordRepository _repo;
        private readonly IPatientRepository _patientRepo;

        public MedicalRecordsController(
            IMedicalRecordRepository repo,
            IPatientRepository patientRepo)
        {
            _repo = repo;
            _patientRepo = patientRepo;
        }

        // GET: api/medicalrecords — Admin + Secretary
        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAll()
        {
            var records = await _repo.GetAllAsync();
            return Ok(records.Select(r => MapToResponse(r)));
        }

        // GET: api/medicalrecords/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _repo.GetByIdAsync(id);
            if (record == null) return NotFound();
            return Ok(MapToResponse(record));
        }

        // GET: api/medicalrecords/patient/3 — سجلات مريض معين
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var records = await _repo.GetByPatientAsync(patientId);
            return Ok(records.Select(r => MapToResponse(r)));
        }

        // GET: api/medicalrecords/doctor/2 — سجلات دكتور معين
        [HttpGet("doctor/{doctorId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetByDoctor(int doctorId)
        {
            var records = await _repo.GetByDoctorAsync(doctorId);
            return Ok(records.Select(r => MapToResponse(r)));
        }

        // POST: api/medicalrecords — Doctor بس
        [HttpPost]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> Create([FromBody] MedicalRecordCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // نتحقق إن المريض موجود
            if (!await _patientRepo.ExistsAsync(dto.PatientId))
                return BadRequest(new { message = "المريض غير موجود" });

            var record = new MedicalRecord
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentId = dto.AppointmentId,
                Diagnosis = dto.Diagnosis,
                Notes = dto.Notes
            };

            var created = await _repo.CreateAsync(record);
            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // PUT: api/medicalrecords/5 — Doctor بس
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> Update(int id, [FromBody] MedicalRecordCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var record = await _repo.GetByIdAsync(id);
            if (record == null) return NotFound();

            record.Diagnosis = dto.Diagnosis;
            record.Notes = dto.Notes;
            record.AppointmentId = dto.AppointmentId;

            await _repo.UpdateAsync(record);
            return NoContent();
        }

        // DELETE: api/medicalrecords/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        // ── Helper — MapToResponse ──────────────────
        private static MedicalRecordResponseDto MapToResponse(MedicalRecord m) => new()
        {
            Id = m.Id,
            PatientId = m.PatientId,
            PatientName = m.Patient?.FullName ?? string.Empty,
            DoctorId = m.DoctorId,
            DoctorName = m.Doctor?.FullName ?? string.Empty,
            AppointmentId = m.AppointmentId,
            Diagnosis = m.Diagnosis,
            Notes = m.Notes,
            Date = m.Date,
            Prescriptions = m.Prescriptions.Select(p => new PrescriptionSummaryDto
            {
                Id = p.Id,
                Date = p.Date,
                ItemsCount = p.Items.Count
            }).ToList()
        };
    }

}
