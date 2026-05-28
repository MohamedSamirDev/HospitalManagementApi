using HospitalManagement.API.DTOs.PharmacyDispense;
using HospitalManagement.API.Enums;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PharmacyController : ControllerBase
    {
        private readonly IPharmacyDispenseRepository _repo;
        private readonly IPrescriptionRepository _prescriptionRepo;
        private readonly IMedicineRepository _medicineRepo;

        public PharmacyController(
            IPharmacyDispenseRepository repo,
            IPrescriptionRepository prescriptionRepo,
            IMedicineRepository medicineRepo)
        {
            _repo = repo;
            _prescriptionRepo = prescriptionRepo;
            _medicineRepo = medicineRepo;
        }

        // GET: api/pharmacy — Admin + Pharmacist
        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> GetAll()
        {
            var dispenses = await _repo.GetAllAsync();
            return Ok(dispenses.Select(d => MapToResponse(d)));
        }

        // GET: api/pharmacy/5
        [HttpGet("{id}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dispense = await _repo.GetByIdAsync(id);
            if (dispense == null) return NotFound();
            return Ok(MapToResponse(dispense));
        }

        // POST: api/pharmacy/dispense — Pharmacist بس
        // ده أهم endpoint — فيه كل منطق التحقق والخصم
        [HttpPost("dispense")]
        [Authorize(Roles = AppRoles.Pharmacist)]
        public async Task<IActionResult> Dispense([FromBody] DispenseCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // 1. نجيب الوصفة مع كل الأدوية بتاعتها
            var prescription = await _prescriptionRepo.GetByIdAsync(dto.PrescriptionId);
            if (prescription == null)
                return NotFound(new { message = "الوصفة غير موجودة" });

            // 2. نتحقق إن الوصفة مش اتصرفت قبل كده
            if (await _repo.PrescriptionAlreadyDispensedAsync(dto.PrescriptionId))
                return Conflict(new { message = "الوصفة دي اتصرفت قبل كده" });

            // 3. نتحقق إن الـ Stock كافي لكل دواء في الوصفة
            foreach (var item in prescription.Items)
            {
                if (!await _medicineRepo.HasSufficientStockAsync(item.MedicineId, item.Quantity))
                {
                    var medicine = await _medicineRepo.GetByIdAsync(item.MedicineId);
                    return BadRequest(new
                    {
                        message = $"الـ Stock مش كافي للدواء: {medicine?.Name}"
                    });
                }
            }

            // 4. نجيب Id الصيدلاني من الـ JWT Token
            var pharmacistId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            // 5. نعمل سجل الصرف
            var dispense = new PharmacyDispense
            {
                PrescriptionId = dto.PrescriptionId,
                PharmacistId = pharmacistId,
                Status = DispenseStatus.Dispensed
            };

            await _repo.CreateAsync(dispense);

            // 6. ننقص الـ Stock لكل دواء في الوصفة
            foreach (var item in prescription.Items)
            {
                await _medicineRepo.DeductStockAsync(item.MedicineId, item.Quantity);
            }

            var createdWithDetails = await _repo.GetByIdAsync(dispense.Id);
            return CreatedAtAction(nameof(GetById), new { id = dispense.Id },
                MapToResponse(createdWithDetails!));
        }

        // POST: api/pharmacy/reject — Pharmacist بس
        [HttpPost("reject/{prescriptionId}")]
        [Authorize(Roles = AppRoles.Pharmacist)]
        public async Task<IActionResult> Reject(int prescriptionId, [FromBody] DispenseRejectDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var prescription = await _prescriptionRepo.GetByIdAsync(prescriptionId);
            if (prescription == null)
                return NotFound(new { message = "الوصفة غير موجودة" });

            if (await _repo.PrescriptionAlreadyDispensedAsync(prescriptionId))
                return Conflict(new { message = "الوصفة دي اتصرفت قبل كده" });

            var pharmacistId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var dispense = new PharmacyDispense
            {
                PrescriptionId = prescriptionId,
                PharmacistId = pharmacistId,
                Status = DispenseStatus.Rejected,
                RejectionReason = dto.RejectionReason
            };

            await _repo.CreateAsync(dispense);
            return Ok(new { message = "تم رفض الوصفة" });
        }

        private static DispenseResponseDto MapToResponse(PharmacyDispense d) => new()
        {
            Id = d.Id,
            PrescriptionId = d.PrescriptionId,
            PatientName = d.Prescription?.Patient?.FullName ?? string.Empty,
            DoctorName = d.Prescription?.Doctor?.FullName ?? string.Empty,
            PharmacistId = d.PharmacistId,
            DispenseDate = d.DispenseDate,
            Status = d.Status.ToString(),
            RejectionReason = d.RejectionReason,
            Items = d.Prescription?.Items.Select(i => new DispenseItemDto
            {
                MedicineName = i.Medicine?.Name ?? string.Empty,
                Quantity = i.Quantity,
                Dosage = i.Dosage,
                Duration = i.Duration
            }).ToList() ?? new()
        };
    }

}
