using FinalProjectAPI.DTOs.AppointmentDTOs;
using FinalProjectAPI.DTOs.MedicalRecordDTOs;
using FinalProjectAPI.DTOs.PatientDTOs;
using FinalProjectAPI.Models;
using FinalProjectAPI.UnitOfWorkPro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinalProjectAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [Authorize(Roles = "Admin,Doctor")] 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDTO>>> GetAll()
        {
            var patients = await _unitOfWork.Patients.GetAllAsync();
            var patientDTOs = patients.Select(p => new PatientDTO
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                FullName = p.FullName,
                Email = p.Email,
                Phone = p.Phone,
                DateOfBirth = p.DateOfBirth,
                Age = p.Age,
                Gender = p.Gender,
                Address = p.Address,
                CreatedAt = p.CreatedAt
            });

            return Ok(patientDTOs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDTO>> GetById(int id)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id);

            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var currentPatient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (currentPatient == null || currentPatient.Id != id)
                    return Forbid(); 
            }

            var patientDTO = new PatientDTO
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                FullName = patient.FullName,
                Email = patient.Email,
                Phone = patient.Phone,
                DateOfBirth = patient.DateOfBirth,
                Age = patient.Age,
                Gender = patient.Gender,
                Address = patient.Address,
                CreatedAt = patient.CreatedAt
            };

            return Ok(patientDTO);
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("my-profile")]
        public async Task<ActionResult<PatientDTO>> GetMyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);

            if (patient == null)
                return NotFound(new { message = "Patient profile not found" });

            var patientDTO = new PatientDTO
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                FullName = patient.FullName,
                Email = patient.Email,
                Phone = patient.Phone,
                DateOfBirth = patient.DateOfBirth,
                Age = patient.Age,
                Gender = patient.Gender,
                Address = patient.Address,
                CreatedAt = patient.CreatedAt
            };

            return Ok(patientDTO);
        }

        [HttpGet("{id}/appointments")]
        public async Task<ActionResult<IEnumerable<AppointmentDTO>>> GetPatientAppointments(int id)
        {
            var patient = await _unitOfWork.Patients.GetPatientWithAppointmentsAsync(id);

            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var currentPatient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (currentPatient == null || currentPatient.Id != id)
                    return Forbid();
            }

            var appointmentDTOs = patient.Appointments.Select(a => new AppointmentDTO
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = patient.FullName,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor.FullName,
                DoctorSpecialization = a.Doctor.Specialization,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status,
                Reason = a.Reason,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            });

            return Ok(appointmentDTOs);
        }

        [HttpGet("{id}/medical-records")]
        public async Task<ActionResult<IEnumerable<MedicalRecordDTO>>> GetPatientMedicalRecords(int id)
        {
            var patient = await _unitOfWork.Patients.GetPatientWithMedicalRecordsAsync(id);

            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var currentPatient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (currentPatient == null || currentPatient.Id != id)
                    return Forbid();
            }

            var recordDTOs = patient.MedicalRecords.Select(m => new MedicalRecordDTO
            {
                Id = m.Id,
                PatientId = m.PatientId,
                PatientName = patient.FullName,
                DoctorId = m.DoctorId,
                DoctorName = m.Doctor.FullName,
                VisitDate = m.VisitDate,
                Diagnosis = m.Diagnosis,
                Treatment = m.Treatment,
                Prescription = m.Prescription,
                CreatedAt = m.CreatedAt
            });

            return Ok(recordDTOs);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<PatientDTO>> Create([FromBody] CreatePatientDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _unitOfWork.Patients.IsEmailUniqueAsync(dto.Email))
                return BadRequest(new { message = "Email already exists" });

            var patient = new Patient
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Address = dto.Address
            };

            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.SaveAsync();

            var patientDTO = new PatientDTO
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                FullName = patient.FullName,
                Email = patient.Email,
                Phone = patient.Phone,
                DateOfBirth = patient.DateOfBirth,
                Age = patient.Age,
                Gender = patient.Gender,
                Address = patient.Address,
                CreatedAt = patient.CreatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patientDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientDTO dto)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id);

            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var currentPatient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (currentPatient == null || currentPatient.Id != id)
                    return Forbid();
            }

            if (!string.IsNullOrEmpty(dto.FirstName))
                patient.FirstName = dto.FirstName;

            if (!string.IsNullOrEmpty(dto.LastName))
                patient.LastName = dto.LastName;

            if (!string.IsNullOrEmpty(dto.Email))
            {
                if (!await _unitOfWork.Patients.IsEmailUniqueAsync(dto.Email, id))
                    return BadRequest(new { message = "Email already exists" });
                patient.Email = dto.Email;
            }

            if (!string.IsNullOrEmpty(dto.Phone))
                patient.Phone = dto.Phone;

            if (dto.DateOfBirth.HasValue)
                patient.DateOfBirth = dto.DateOfBirth.Value;

            if (!string.IsNullOrEmpty(dto.Gender))
                patient.Gender = dto.Gender;

            if (!string.IsNullOrEmpty(dto.Address))
                patient.Address = dto.Address;

            _unitOfWork.Patients.Update(patient);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id);

            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            _unitOfWork.Patients.Delete(patient);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
