using FinalProjectAPI.DTOs.AppointmentDTOs;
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
    public class AppointmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDTO>>> GetAll()
        {
            var appointments = await _unitOfWork.Appointments.GetAllAsync();

            var appointmentDTOs = new List<AppointmentDTO>();
            foreach (var a in appointments)
            {
                var appointment = await _unitOfWork.Appointments.GetAppointmentWithDetailsAsync(a.Id);
                if (appointment != null)
                {
                    appointmentDTOs.Add(new AppointmentDTO
                    {
                        Id = appointment.Id,
                        PatientId = appointment.PatientId,
                        PatientName = appointment.Patient.FullName,
                        DoctorId = appointment.DoctorId,
                        DoctorName = appointment.Doctor.FullName,
                        DoctorSpecialization = appointment.Doctor.Specialization,
                        AppointmentDate = appointment.AppointmentDate,
                        Status = appointment.Status,
                        Reason = appointment.Reason,
                        Notes = appointment.Notes,
                        CreatedAt = appointment.CreatedAt
                    });
                }
            }

            return Ok(appointmentDTOs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentDTO>> GetById(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetAppointmentWithDetailsAsync(id);

            if (appointment == null)
                return NotFound(new { message = "Appointment not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (patient == null || appointment.PatientId != patient.Id)
                    return Forbid(); 
            }

            var appointmentDTO = new AppointmentDTO
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = appointment.Patient.FullName,
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.Doctor.FullName,
                DoctorSpecialization = appointment.Doctor.Specialization,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status,
                Reason = appointment.Reason,
                Notes = appointment.Notes,
                CreatedAt = appointment.CreatedAt
            };

            return Ok(appointmentDTO);
        }

        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<AppointmentDTO>>> GetUpcoming()
        {
            var appointments = await _unitOfWork.Appointments.GetUpcomingAppointmentsAsync();

            var appointmentDTOs = appointments.Select(a => new AppointmentDTO
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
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

        [Authorize(Roles = "Patient")]
        [HttpGet("my-appointments")]
        public async Task<ActionResult<IEnumerable<AppointmentDTO>>> GetMyAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);

            if (patient == null)
                return NotFound(new { message = "Patient profile not found" });

            var patientWithAppointments = await _unitOfWork.Patients.GetPatientWithAppointmentsAsync(patient.Id);

            var appointmentDTOs = patientWithAppointments.Appointments.Select(a => new AppointmentDTO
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

        [Authorize(Roles = "Doctor")]
        [HttpGet("doctor-appointments")]
        public async Task<ActionResult<IEnumerable<AppointmentDTO>>> GetDoctorAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await _unitOfWork.Doctors.FirstOrDefaultAsync(d => d.ApplicationUserId == userId);

            if (doctor == null)
                return NotFound(new { message = "Doctor profile not found" });

            var appointments = await _unitOfWork.Appointments.GetAppointmentsByDoctorAsync(doctor.Id);

            var appointmentDTOs = appointments.Select(a => new AppointmentDTO
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = a.Patient.FullName,
                DoctorId = a.DoctorId,
                DoctorName = doctor.FullName,
                DoctorSpecialization = doctor.Specialization,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status,
                Reason = a.Reason,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            });

            return Ok(appointmentDTOs);
        }

        [Authorize(Roles = "Patient,Admin")]
        [HttpPost]
        public async Task<ActionResult<AppointmentDTO>> Create([FromBody] CreateAppointmentDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (patient == null)
                    return NotFound(new { message = "Patient profile not found" });

                dto.PatientId = patient.Id;
            }
            else
            {
                var patient = await _unitOfWork.Patients.GetByIdAsync(dto.PatientId);
                if (patient == null)
                    return BadRequest(new { message = "Patient not found" });
            }

            var doctor = await _unitOfWork.Doctors.GetByIdAsync(dto.DoctorId);
            if (doctor == null)
                return BadRequest(new { message = "Doctor not found" });

            if (dto.AppointmentDate <= DateTime.Now)
                return BadRequest(new { message = "Appointment date must be in the future" });

            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentDate = dto.AppointmentDate,
                Reason = dto.Reason,
                Notes = dto.Notes,
                Status = "Scheduled"
            };

            await _unitOfWork.Appointments.AddAsync(appointment);
            await _unitOfWork.SaveAsync();

            var patient2 = await _unitOfWork.Patients.GetByIdAsync(dto.PatientId);

            var appointmentDTO = new AppointmentDTO
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = patient2.FullName,
                DoctorId = appointment.DoctorId,
                DoctorName = doctor.FullName,
                DoctorSpecialization = doctor.Specialization,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status,
                Reason = appointment.Reason,
                Notes = appointment.Notes,
                CreatedAt = appointment.CreatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointmentDTO);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDTO dto)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);

            if (appointment == null)
                return NotFound(new { message = "Appointment not found" });

            if (dto.AppointmentDate.HasValue)
            {
                if (dto.AppointmentDate <= DateTime.Now)
                    return BadRequest(new { message = "Appointment date must be in the future" });
                appointment.AppointmentDate = dto.AppointmentDate.Value;
            }

            if (!string.IsNullOrEmpty(dto.Status))
                appointment.Status = dto.Status;

            if (!string.IsNullOrEmpty(dto.Reason))
                appointment.Reason = dto.Reason;

            if (dto.Notes != null)
                appointment.Notes = dto.Notes;

            _unitOfWork.Appointments.Update(appointment);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);

            if (appointment == null)
                return NotFound(new { message = "Appointment not found" });

            _unitOfWork.Appointments.Delete(appointment);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [Authorize(Roles = "Patient,Admin")]
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);

            if (appointment == null)
                return NotFound(new { message = "Appointment not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (patient == null || appointment.PatientId != patient.Id)
                    return Forbid();
            }

            appointment.Status = "Cancelled";
            _unitOfWork.Appointments.Update(appointment);
            await _unitOfWork.SaveAsync();

            return Ok(new { message = "Appointment cancelled successfully" });
        }

        [Authorize(Roles = "Doctor")]
        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);

            if (appointment == null)
                return NotFound(new { message = "Appointment not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await _unitOfWork.Doctors.FirstOrDefaultAsync(d => d.ApplicationUserId == userId);

            if (doctor == null || appointment.DoctorId != doctor.Id)
                return Forbid();

            appointment.Status = "Completed";
            _unitOfWork.Appointments.Update(appointment);
            await _unitOfWork.SaveAsync();

            return Ok(new { message = "Appointment completed successfully" });
        }
    }
}
