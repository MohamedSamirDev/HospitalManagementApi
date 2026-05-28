using AutoMapper;
using HospitalManagement.API.DTOs.Patient;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _repo;
        private readonly IMapper _mapper;

        public PatientController(IPatientRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles=$"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _repo.GetAllAsync();
            var patientDto = _mapper.Map<List<PatientResponseDto>>(patients);
            return Ok(patientDto);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patientId = await _repo.GetByIdAsync(id);
            if (patientId == null) return NotFound();

            var patientDto = _mapper.Map<PatientResponseDto>(patientId);
            return Ok(patientDto);

        }

        [HttpGet("national-id/{nationalId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetByNationalId(string nationalId)
        {
           var nationalIdPatient= await _repo.GetByNationalIdAsync(nationalId);
            if(nationalIdPatient == null) return NotFound();
            var patientDto = _mapper.Map<PatientResponseDto>(nationalIdPatient);
            return Ok(patientDto);
        }

        [HttpPost]
        [Authorize(Roles =$"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> Create([FromBody] CreatePatientDto dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            if(await _repo.NationalIdExistsAsync(dto.NationalId))
                return BadRequest(new { message = "This national ID number already exists." });

            var patient = new Patient
            {
                FullName = dto.FullName,
                Gender = dto.Gender,
                EmergencyContact = dto.EmergencyContact,
                Address = dto.Address,
                BloodType = dto.BloodType,
                Age = dto.Age,
                NationalId = dto.NationalId,
                Phone= dto.Phone,
                
            };

          var created= await _repo.CreateAsync(patient);
            var patientDto = _mapper.Map<PatientResponseDto>(patient);
            return CreatedAtAction(nameof(GetById), new { Id = created.Id }, patientDto);
        }


        [HttpPut("{id}")]
        [Authorize(Roles =$"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreatePatientDto patientDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var patient = await _repo.GetByIdAsync(id);
            if (patient == null) return NotFound();

            patient.FullName=patientDto.FullName;
            patient.Address=patientDto.Address;
            patient.Age=patientDto.Age;
            patient.BloodType=patientDto.BloodType;
            patient.EmergencyContact=patientDto.EmergencyContact;
            patient.Phone=patientDto.Phone;
            patient.Gender=patientDto.Gender;

            await _repo.UpdateAsync(patient);
            return NoContent();
            
        }
        [HttpDelete("{id}")]
        [Authorize(Roles =AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();

        }


    }
}
