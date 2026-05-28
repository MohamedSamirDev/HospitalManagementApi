using HospitalManagement.API.DTOs.Medicine;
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
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineRepository _repo;
        private readonly IMedicineCategoryRepository _categoryRepo;

        public MedicinesController(IMedicineRepository repo, IMedicineCategoryRepository categoryRepo)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
        }

        // GET: api/medicines
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var medicines = await _repo.GetAllAsync();
            return Ok(medicines.Select(m => MapToResponse(m)));
        }

        // GET: api/medicines/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var medicine = await _repo.GetByIdAsync(id);
            if (medicine == null) return NotFound();
            return Ok(MapToResponse(medicine));
        }

        // GET: api/medicines/category/3
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var medicines = await _repo.GetByCategoryAsync(categoryId);
            return Ok(medicines.Select(m => MapToResponse(m)));
        }

        // GET: api/medicines/lowstock — تحذير مخزون منخفض
        [HttpGet("lowstock")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> GetLowStock()
        {
            var medicines = await _repo.GetLowStockAsync();
            return Ok(medicines.Select(m => MapToResponse(m)));
        }

        // GET: api/medicines/nearexpiry — تحذير قرب انتهاء الصلاحية
        [HttpGet("nearexpiry")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> GetNearExpiry()
        {
            var medicines = await _repo.GetNearExpiryAsync();
            return Ok(medicines.Select(m => MapToResponse(m)));
        }

        // POST: api/medicines — Admin بس
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] MedicineCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (!await _categoryRepo.ExistsAsync(dto.CategoryId))
                return BadRequest(new { message = "التصنيف غير موجود" });

            var medicine = new Medicine
            {
                Name = dto.Name,
                Stock = dto.Stock,
                Unit = dto.Unit,
                Price = dto.Price,
                ExpiryDate = dto.ExpiryDate,
                CategoryId = dto.CategoryId
            };

            var created = await _repo.CreateAsync(medicine);
            var createdWithDetails = await _repo.GetByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                MapToResponse(createdWithDetails!));
        }

        // PUT: api/medicines/5 — Admin بس
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] MedicineCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var medicine = await _repo.GetByIdAsync(id);
            if (medicine == null) return NotFound();
            if (!await _categoryRepo.ExistsAsync(dto.CategoryId))
                return BadRequest(new { message = "التصنيف غير موجود" });

            medicine.Name = dto.Name;
            medicine.Stock = dto.Stock;
            medicine.Unit = dto.Unit;
            medicine.Price = dto.Price;
            medicine.ExpiryDate = dto.ExpiryDate;
            medicine.CategoryId = dto.CategoryId;

            await _repo.UpdateAsync(medicine);
            return NoContent();
        }

        // PATCH: api/medicines/5/addstock — Admin + Pharmacist
        [HttpPatch("{id}/addstock")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Pharmacist}")]
        public async Task<IActionResult> AddStock(int id, [FromBody] MedicineUpdateStockDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var medicine = await _repo.GetByIdAsync(id);
            if (medicine == null) return NotFound();
            await _repo.AddStockAsync(id, dto.Quantity);
            return NoContent();
        }

        // DELETE: api/medicines/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        private static MedicineResponseDto MapToResponse(Medicine m) => new()
        {
            Id = m.Id,
            Name = m.Name,
            Stock = m.Stock,
            Unit = m.Unit,
            Price = m.Price,
            ExpiryDate = m.ExpiryDate,
            CategoryId = m.CategoryId,
            CategoryName = m.Category?.Name ?? string.Empty
        };
    }

}
