using HospitalManagement.API.DTOs.Invoice;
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
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceRepository _repo;
        private readonly IPatientRepository _patientRepo;

        public InvoicesController(
            IInvoiceRepository repo,
            IPatientRepository patientRepo)
        {
            _repo = repo;
            _patientRepo = patientRepo;
        }

        // GET: api/invoices — Admin + Secretary
        [HttpGet]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAll()
        {
            var invoices = await _repo.GetAllAsync();
            return Ok(invoices.Select(i => MapToResponse(i)));
        }

        // GET: api/invoices/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var invoice = await _repo.GetByIdAsync(id);
            if (invoice == null) return NotFound();
            return Ok(MapToResponse(invoice));
        }

        // GET: api/invoices/patient/3 — فواتير مريض معين
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var invoices = await _repo.GetByPatientAsync(patientId);
            return Ok(invoices.Select(i => MapToResponse(i)));
        }

        // GET: api/invoices/status/0 — فواتير بحالة معينة
        [HttpGet("status/{status}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetByStatus(InvoiceStatus status)
        {
            var invoices = await _repo.GetByStatusAsync(status);
            return Ok(invoices.Select(i => MapToResponse(i)));
        }

        // POST: api/invoices — Admin + Secretary
        [HttpPost]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> Create([FromBody] InvoiceCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // نتحقق إن المريض موجود
            if (!await _patientRepo.ExistsAsync(dto.PatientId))
                return BadRequest(new { message = "المريض غير موجود" });

            // بنبني الـ Invoice مع الـ Items دفعة واحدة
            var invoice = new Invoice
            {
                PatientId = dto.PatientId,
                AppointmentId = dto.AppointmentId,
                AdmissionId = dto.AdmissionId,
                Items = dto.Items.Select(item => new InvoiceItem
                {
                    Description = item.Description,
                    Amount = item.Amount,
                    Type = item.Type
                }).ToList()
            };

            // CreateAsync بيحسب الـ TotalAmount تلقائياً
            var created = await _repo.CreateAsync(invoice);
            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // PATCH: api/invoices/5/status — تغيير حالة الفاتورة
        [HttpPatch("{id}/status")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] InvoiceUpdateStatusDto dto)
        {
            var invoice = await _repo.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            // منقدرش نغير فاتورة ملغية
            if (invoice.Status == InvoiceStatus.Cancelled)
                return BadRequest(new { message = "مش ممكن تغيير فاتورة ملغية" });

            await _repo.UpdateStatusAsync(id, dto.Status);
            return NoContent();
        }

        // DELETE: api/invoices/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _repo.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            // منمسحش فاتورة اتدفعت
            if (invoice.Status == InvoiceStatus.Paid)
                return BadRequest(new { message = "مش ممكن حذف فاتورة مدفوعة" });

            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return BadRequest();
            return NoContent();
        }

        // ── Helper — MapToResponse ──────────────────
        private static InvoiceResponseDto MapToResponse(Invoice i) => new()
        {
            Id = i.Id,
            PatientId = i.PatientId,
            PatientName = i.Patient?.FullName ?? string.Empty,
            AppointmentId = i.AppointmentId,
            AdmissionId = i.AdmissionId,
            TotalAmount = i.TotalAmount,
            Status = i.Status.ToString(),
            CreatedAt = i.CreatedAt,
            Items = i.Items.Select(item => new InvoiceItemResponseDto
            {
                Id = item.Id,
                Description = item.Description,
                Amount = item.Amount,
                Type = item.Type.ToString()
            }).ToList()
        };
    }

}
