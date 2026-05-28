using HospitalManagement.API.DTOs.Doctor;
using HospitalManagement.API.DTOs.Specialty;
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
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyRepository _repo;

        public SpecialtiesController(ISpecialtyRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
           var specialty= await _repo.GetAllAsync();
            var result = specialty.Select(s => new SpecialtyResponseDto
            {
                Id=s.Id,
                Name=s.Name,
                Description=s.Description,
                DoctorsCount=s.Doctors.Count,

            });

            return Ok(result);
          
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
           var specialty=await _repo.GetByIdAsync(Id);
            if (specialty == null) return NotFound();

            var result = new SpecialtyResponseDto
            {
                Id = specialty.Id,
                Name = specialty.Name,
                Description = specialty.Description,
                DoctorsCount = specialty.Doctors.Count,
                Doctors = specialty.Doctors.Select(d => new DoctorSummaryDto
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    Email = d.Email,
                }).ToList()

            };
            return Ok(result);

        }
        [HttpPost]
        [Authorize(Roles =AppRoles.Admin)]         
        public async Task<IActionResult> Create([FromBody]CreateSpecialtyDto dto)
        {
            if(!ModelState.IsValid) return BadRequest();
            var specialty = new Specialty
            {
                Name = dto.Name,
                Description = dto.Description
            };

            var created =  await _repo.CreateAsync(specialty);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
              new SpecialtyResponseDto 
              { Id = created.Id,
                Name = created.Name,
                Description = created.Description
              });


        }
        //Api/Specialties/id
        [HttpPut("{id}")]
        [Authorize(Roles =AppRoles.Admin)]
        public async Task<IActionResult> Update(int id,[FromBody] CreateSpecialtyDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var specialty = await _repo.GetByIdAsync(id);
            if (specialty == null) return NotFound();

            specialty.Name = dto.Name;
            specialty.Description = dto.Description;

            await _repo.UpdateAsync(specialty);
            return NoContent();



        }
        [HttpDelete("{id}")]
        [Authorize(Roles =AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted= await _repo.DeleteAsync(id);
            if(!deleted) return NotFound();
            return NoContent();
        }

    }
}
