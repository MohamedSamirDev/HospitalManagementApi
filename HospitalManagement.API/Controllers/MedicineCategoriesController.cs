using HospitalManagement.API.DTOs.MedicineCategory;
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
    public class MedicineCategoriesController : ControllerBase
    {
        private readonly IMedicineCategoryRepository _repo;
        public MedicineCategoriesController(IMedicineCategoryRepository repo) => _repo = repo;

        // GET: api/medicinecategories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _repo.GetAllAsync();
            return Ok(categories.Select(c => new MedicineCategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                MedicinesCount = c.Medicines.Count
            }));
        }

        // GET: api/medicinecategories/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(new MedicineCategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                MedicinesCount = category.Medicines.Count
            });
        }

        // POST: api/medicinecategories — Admin بس
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] MedicineCategoryCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var category = new MedicineCategory { Name = dto.Name, Description = dto.Description };
            var created = await _repo.CreateAsync(category);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                new MedicineCategoryResponseDto { Id = created.Id, Name = created.Name, Description = created.Description });
        }

        // PUT: api/medicinecategories/5 — Admin بس
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] MedicineCategoryCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var category = await _repo.GetByIdAsync(id);
            if (category == null) return NotFound();
            category.Name = dto.Name;
            category.Description = dto.Description;
            await _repo.UpdateAsync(category);
            return NoContent();
        }

        // DELETE: api/medicinecategories/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }

}
