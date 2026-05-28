using AutoMapper;
using HospitalManagement.API.DTOs.Appointment;
using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IPatientRepository _patientRepo;
        private readonly IDoctorRepository _doctorRepo;
        private readonly ISecretaryRepository _secretaryRepo;
        private readonly IMapper _mapper;

        public AppointmentsController
            (IAppointmentRepository appointmentRepo,
            IPatientRepository patientRepo,
            IDoctorRepository doctorRepo,
            ISecretaryRepository secretaryRepo,
            IMapper mapper
            )
        {
            _appointmentRepo = appointmentRepo;
            _patientRepo = patientRepo;
            _doctorRepo = doctorRepo;
            _mapper = mapper;
            _secretaryRepo = secretaryRepo;
        }

        [HttpGet]
        [Authorize(Roles =$"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetAll()
        {
           var appointment= await _appointmentRepo.GetAllAsync();
            var appointmentResponse = _mapper.Map<List<AppointmentResponseDto>>(appointment);
            return Ok(appointmentResponse);
        }


        [HttpGet("{id}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentRepo.GetByIdAsync(id);
            if (appointment == null) return NotFound();

            var appointmentResponse = _mapper.Map<AppointmentResponseDto>(appointment);
            return Ok(appointmentResponse);

        }
        [HttpGet("patient-id/{patientId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task <IActionResult> GetByPatient(int patientId)
        {
            var Patient_appointments = await _appointmentRepo.GetByPatientAsync(patientId);

            if (Patient_appointments == null || !Patient_appointments.Any())
                return NotFound();

            var result = _mapper.Map<List<AppointmentResponseDto>>(Patient_appointments);

            return Ok(result);
        }

        [HttpGet("doctor-id/{doctorId}")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task<IActionResult> GetByDoctor(int doctorId)
        {
            var doctorAppiontment=await _appointmentRepo.GetByDoctorAsync(doctorId);
            if (doctorAppiontment == null || !doctorAppiontment.Any()) return NotFound();

            var result = _mapper.Map<List<AppointmentResponseDto>>(doctorAppiontment);

            return Ok(result);

        }
        [HttpGet("by-date")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> GetByDate([FromQuery] DateTime date)
        {
            var appointments = await _appointmentRepo.GetByDateAsync(date);

            if (appointments == null || !appointments.Any())
                return NotFound();

            var result = _mapper.Map<List<AppointmentResponseDto>>(appointments);

            return Ok(result);
        }
        
        [HttpPost]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary}")]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if patient exists
            if (!await _patientRepo.ExistsAsync(dto.PatientId))
                return BadRequest(new { message = "Patient not found" });

            // Check if doctor exists
            var doctor = await _doctorRepo.GetByIdAsync(dto.DoctorId);

            if (doctor == null)
                return BadRequest(new { message = "Doctor not found" });

            // Check if doctor is available
            if (!doctor.IsAvailable)
                return BadRequest(new { message = "Doctor is currently unavailable" });

            // Check doctor's working day
            var dayName = dto.Date.DayOfWeek.ToString();

            if (!doctor.WorkingDays.Contains(dayName))
                return BadRequest(new { message = $"Doctor does not work on {dayName}" });

            // Check appointment conflict
            if (await _appointmentRepo.HasConflictAsync(dto.DoctorId, dto.Date, dto.Time))
                return Conflict(new { message = "Doctor already has another appointment at the same time" });

            // Get logged-in user id from JWT token
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized();

            // Get secretary entity using UserId
            var secretary = await _secretaryRepo.GetByUserIdAsync(userIdString);

            if (secretary == null)
                return BadRequest(new { message = "Secretary is not registered in the system" });

            // Create appointment
            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                SecretaryId = secretary.Id,
                Date = dto.Date,
                Time = dto.Time,
                Notes = dto.Notes
            };

            // Save appointment
            var created = await _appointmentRepo.CreateAsync(appointment);

            // Get full appointment details with Includes
            var createdWithDetails = await _appointmentRepo.GetByIdAsync(created.Id);

            // Map entity to response DTO
            var result = _mapper.Map<AppointmentResponseDto>(createdWithDetails);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, result);
        }
        [HttpPut("{id}/status")]
        [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Secretary},{AppRoles.Doctor}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] AppointmentUpdateStatusDto dto)
        {
            var appointment = await _appointmentRepo.GetByIdAsync(id);
            if (appointment == null) return NotFound();

            var updated = await _appointmentRepo.UpdateStatusAsync(id, dto.Status);
            if (!updated) return BadRequest();
            return NoContent();
        }

        // DELETE: api/appointments/5 — Admin بس
        [HttpDelete("{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _appointmentRepo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }




    }
}

