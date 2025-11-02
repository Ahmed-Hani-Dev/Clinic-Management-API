using FinalProjectAPI.DTOs.DoctorDTOs;
using FinalProjectAPI.Models;
using FinalProjectAPI.UnitOfWorkPro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDTO>>> GetAll()
        {
            var doctors = await _unitOfWork.Doctors.GetAllAsync();
            var doctorDTOs = doctors.Select(d => new DoctorDTO
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                FullName = d.FullName,
                Email = d.Email,
                Phone = d.Phone,
                Specialization = d.Specialization,
                LicenseNumber = d.LicenseNumber,
                ConsultationFee = d.ConsultationFee,
                WorkingHours = d.WorkingHours,
                CreatedAt = d.CreatedAt
            });

            return Ok(doctorDTOs);
        }

        [AllowAnonymous]

        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorDTO>> GetById(int id)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);

            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            var doctorDTO = new DoctorDTO
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                FullName = doctor.FullName,
                Email = doctor.Email,
                Phone = doctor.Phone,
                Specialization = doctor.Specialization,
                LicenseNumber = doctor.LicenseNumber,
                ConsultationFee = doctor.ConsultationFee,
                WorkingHours = doctor.WorkingHours,
                CreatedAt = doctor.CreatedAt
            };

            return Ok(doctorDTO);
        }

        [AllowAnonymous]

        [HttpGet("specialization/{specialization}")]
        public async Task<ActionResult<IEnumerable<DoctorDTO>>> GetBySpecialization(string specialization)
        {
            var doctors = await _unitOfWork.Doctors.GetDoctorsBySpecializationAsync(specialization);

            var doctorDTOs = doctors.Select(d => new DoctorDTO
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                FullName = d.FullName,
                Email = d.Email,
                Phone = d.Phone,
                Specialization = d.Specialization,
                LicenseNumber = d.LicenseNumber,
                ConsultationFee = d.ConsultationFee,
                WorkingHours = d.WorkingHours,
                CreatedAt = d.CreatedAt
            });

            return Ok(doctorDTOs);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult<DoctorDTO>> Create([FromBody] CreateDoctorDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _unitOfWork.Doctors.IsEmailUniqueAsync(dto.Email))
                return BadRequest(new { message = "Email already exists" });

            if (!await _unitOfWork.Doctors.IsLicenseNumberUniqueAsync(dto.LicenseNumber))
                return BadRequest(new { message = "License number already exists" });

            var doctor = new Doctor
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Specialization = dto.Specialization,
                LicenseNumber = dto.LicenseNumber,
                ConsultationFee = dto.ConsultationFee,
                WorkingHours = dto.WorkingHours
            };

            await _unitOfWork.Doctors.AddAsync(doctor);
            await _unitOfWork.SaveAsync();

            var doctorDTO = new DoctorDTO
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                FullName = doctor.FullName,
                Email = doctor.Email,
                Phone = doctor.Phone,
                Specialization = doctor.Specialization,
                LicenseNumber = doctor.LicenseNumber,
                ConsultationFee = doctor.ConsultationFee,
                WorkingHours = doctor.WorkingHours,
                CreatedAt = doctor.CreatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctorDTO);
        }

        [Authorize(Roles = "Admin,Doctor")]

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDTO dto)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);

            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            if (!string.IsNullOrEmpty(dto.FirstName))
                doctor.FirstName = dto.FirstName;

            if (!string.IsNullOrEmpty(dto.LastName))
                doctor.LastName = dto.LastName;

            if (!string.IsNullOrEmpty(dto.Email))
            {
                if (!await _unitOfWork.Doctors.IsEmailUniqueAsync(dto.Email, id))
                    return BadRequest(new { message = "Email already exists" });
                doctor.Email = dto.Email;
            }

            if (!string.IsNullOrEmpty(dto.Phone))
                doctor.Phone = dto.Phone;

            if (!string.IsNullOrEmpty(dto.Specialization))
                doctor.Specialization = dto.Specialization;

            if (dto.ConsultationFee.HasValue)
                doctor.ConsultationFee = dto.ConsultationFee.Value;

            if (!string.IsNullOrEmpty(dto.WorkingHours))
                doctor.WorkingHours = dto.WorkingHours;

            _unitOfWork.Doctors.Update(doctor);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);

            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            _unitOfWork.Doctors.Delete(doctor);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
