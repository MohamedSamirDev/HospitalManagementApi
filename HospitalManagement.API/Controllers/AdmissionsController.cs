using HospitalManagement.API.DTOs.PatientAdmission;
using HospitalManagement.API.Enums;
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
    public class AdmissionsController : ControllerBase
    {
        private readonly IAdmissionRepository _repo;
        private readonly IPatientRepository _patientRepo;
        private readonly IBedRepository _bedRepo;
        private readonly IDoctorRepository _doctorRepo;

        public AdmissionsController(
            IAdmissionRepository repo,
            IPatientRepository patientRepo,
            IBedRepository bedRepo,
            IDoctorRepository doctorRepo)
        {
            _repo = repo;
            _patientRepo = patientRepo;
            _bedRepo = bedRepo;
            _doctorRepo = doctorRepo;
        }

        // GET: api/admissions — Admin + Secretary + Nurse
        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Nurse}")]
        public async Task<IActionResult> GetAll()
        {
            var admissions = await _repo.GetAllAsync();
            return Ok(admissions.Select(a => MapToResponse(a)));
        }

        // GET: api/admissions/active — المرضى اللي جوا المستشفى دلوقتي
        [HttpGet("active")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Nurse},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetActive()
        {
            var admissions = await _repo.GetActiveAdmissionsAsync();
            return Ok(admissions.Select(a => MapToResponse(a)));
        }

        // GET: api/admissions/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var admission = await _repo.GetByIdAsync(id);
            if (admission == null) return NotFound();
            return Ok(MapToResponse(admission));
        }

        // GET: api/admissions/patient/3 — تاريخ دخول مريض معين
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor},{AppRoles.Nurse}")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var admissions = await _repo.GetByPatientAsync(patientId);
            return Ok(admissions.Select(a => MapToResponse(a)));
        }

        // POST: api/admissions — Admin + Secretary
        [HttpPost]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> Create([FromBody] AdmissionCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // نتحقق إن المريض موجود
            if (!await _patientRepo.ExistsAsync(dto.PatientId))
                return BadRequest(new { message = "المريض غير موجود" });

            // نتحقق إن الدكتور موجود
            if (!await _doctorRepo.ExistsAsync(dto.DoctorId))
                return BadRequest(new { message = "الدكتور غير موجود" });

            // نجيب السرير ونتحقق إنه Available
            var bed = await _bedRepo.GetByIdAsync(dto.BedId);
            if (bed == null)
                return BadRequest(new { message = "السرير غير موجود" });

            if (bed.Status != BedStatus.Available)
                return BadRequest(new { message = "السرير مش متاح دلوقتي" });

            // نتحقق إن المريض مش موجود بالفعل في المستشفى
            var existingAdmission = await _repo.GetActiveAdmissionByPatientAsync(dto.PatientId);
            if (existingAdmission != null)
                return Conflict(new { message = "المريض موجود بالفعل في المستشفى" });

            // نعمل الـ Admission
            var admission = new PatientAdmission
            {
                PatientId = dto.PatientId,
                BedId = dto.BedId,
                DoctorId = dto.DoctorId,
                Reason = dto.Reason
            };

            var created = await _repo.CreateAsync(admission);

            // نغير الـ Bed لـ Occupied تلقائياً
            await _bedRepo.UpdateStatusAsync(dto.BedId, BedStatus.Occupied);

            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // PATCH: api/admissions/5/discharge — خروج المريض
        [HttpPatch("{id}/discharge")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> Discharge(int id)
        {
            var admission = await _repo.GetByIdAsync(id);
            if (admission == null) return NotFound();

            if (admission.DischargeDate != null)
                return BadRequest(new { message = "المريض خرج بالفعل" });

            // DischargeAsync بتحدث الـ Admission والـ Bed في نفس الوقت
            var discharged = await _repo.DischargeAsync(id);
            if (!discharged) return BadRequest();

            return NoContent();
        }

        private static AdmissionResponseDto MapToResponse(PatientAdmission a) => new()
        {
            Id = a.Id,
            PatientId = a.PatientId,
            PatientName = a.Patient?.FullName ?? string.Empty,
            BedId = a.BedId,
            BedNumber = a.Bed?.BedNumber ?? string.Empty,
            RoomNumber = a.Bed?.Room?.RoomNumber ?? string.Empty,
            DoctorId = a.DoctorId,
            DoctorName = a.Doctor?.FullName ?? string.Empty,
            AdmissionDate = a.AdmissionDate,
            DischargeDate = a.DischargeDate,
            Reason = a.Reason
        };
    }
}


