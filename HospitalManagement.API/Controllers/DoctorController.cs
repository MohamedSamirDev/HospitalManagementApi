using AutoMapper;
using HospitalManagement.API.DTOs.Doctor;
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
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorRepository _doctorsRepo;
        private readonly ISpecialtyRepository _specialtysRepo;
        private readonly IMapper _mapper;

        public DoctorController(IDoctorRepository doctorRepo, ISpecialtyRepository specialtyRepo, IMapper mapper)
        {
            _doctorsRepo = doctorRepo;
            _specialtysRepo = specialtyRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorsRepo.GetAllAsync();
            var response = _mapper.Map<IEnumerable<DoctorResponseDto>>(doctors);
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _doctorsRepo.GetByIdAsync(id);
            if (doctor == null) return NotFound();
            var doctorDto = _mapper.Map<DoctorResponseDto>(doctor);

            return Ok(doctorDto);
        }
        [HttpGet("specialty/{specialtyId}")]
        public async Task<IActionResult> GetBySpecialty(int specialtyId)
        {
            var doctors = await _doctorsRepo.GetBySpecialtyAsync(specialtyId);
            var result = _mapper.Map<IEnumerable<DoctorResponseDto>>(doctors); 
            return Ok(result);
        }


        [HttpPost]
        [Authorize(Roles =AppRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto)
        {
            if (!await _specialtysRepo.ExistsAsync(dto.SpecialtyId))
                return BadRequest(new { message = "The specialization does not exist" });

            if (!ModelState.IsValid) return BadRequest();
            var Doctor = new Doctor
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                ConsultationFee = dto.ConsultationFee,
                WorkingDays = dto.WorkingDays,
                SpecialtyId = dto.SpecialtyId,
            };
            var created = await _doctorsRepo.CreateAsync(Doctor);
            var createdWithDetails = _mapper.Map<DoctorResponseDto>(created);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                createdWithDetails
                );



        }
        [HttpPut("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] CreateDoctorDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var doctors = await _doctorsRepo.GetByIdAsync(id);
            if (doctors == null) return NotFound();

            if (!await _specialtysRepo.ExistsAsync(dto.SpecialtyId))
                return BadRequest(new { message = "The specialization does not exist" });



            doctors.FullName = dto.FullName;
            doctors.Email = dto.Email;
            doctors.ConsultationFee = dto.ConsultationFee;
            doctors.WorkingDays = dto.WorkingDays;
            doctors.SpecialtyId = dto.SpecialtyId;
            doctors.Phone = dto.Phone;


            var updatesDoctor = await _doctorsRepo.UpdateAsync(doctors);

            return NoContent();


        }
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
          var deleted= await _doctorsRepo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();

        }


    }
}
