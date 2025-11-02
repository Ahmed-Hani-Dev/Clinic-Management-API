using FinalProjectAPI.DTOs.MedicalRecordDTOs;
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
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public MedicalRecordsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalRecordDTO>>> GetAll()
        {
            var records = await _unitOfWork.MedicalRecords.GetAllAsync();

            var recordDTOs = new List<MedicalRecordDTO>();
            foreach (var r in records)
            {
                var record = await _unitOfWork.MedicalRecords.GetRecordWithDetailsAsync(r.Id);
                if (record != null)
                {
                    recordDTOs.Add(new MedicalRecordDTO
                    {
                        Id = record.Id,
                        PatientId = record.PatientId,
                        PatientName = record.Patient.FullName,
                        DoctorId = record.DoctorId,
                        DoctorName = record.Doctor.FullName,
                        VisitDate = record.VisitDate,
                        Diagnosis = record.Diagnosis,
                        Treatment = record.Treatment,
                        Prescription = record.Prescription,
                        CreatedAt = record.CreatedAt
                    });
                }
            }

            return Ok(recordDTOs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedicalRecordDTO>> GetById(int id)
        {
            var record = await _unitOfWork.MedicalRecords.GetRecordWithDetailsAsync(id);

            if (record == null)
                return NotFound(new { message = "Medical record not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Patient")
            {
                var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
                if (patient == null || record.PatientId != patient.Id)
                    return Forbid();
            }

            var recordDTO = new MedicalRecordDTO
            {
                Id = record.Id,
                PatientId = record.PatientId,
                PatientName = record.Patient.FullName,
                DoctorId = record.DoctorId,
                DoctorName = record.Doctor.FullName,
                VisitDate = record.VisitDate,
                Diagnosis = record.Diagnosis,
                Treatment = record.Treatment,
                Prescription = record.Prescription,
                CreatedAt = record.CreatedAt
            };

            return Ok(recordDTO);
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("my-records")]
        public async Task<ActionResult<IEnumerable<MedicalRecordDTO>>> GetMyRecords()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);

            if (patient == null)
                return NotFound(new { message = "Patient profile not found" });

            var patientWithRecords = await _unitOfWork.Patients.GetPatientWithMedicalRecordsAsync(patient.Id);

            var recordDTOs = patientWithRecords.MedicalRecords.Select(m => new MedicalRecordDTO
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

        [Authorize(Roles = "Doctor")]
        [HttpPost]
        public async Task<ActionResult<MedicalRecordDTO>> Create([FromBody] CreateMedicalRecordDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await _unitOfWork.Doctors.FirstOrDefaultAsync(d => d.ApplicationUserId == userId);

            if (doctor == null)
                return NotFound(new { message = "Doctor profile not found" });

            dto.DoctorId = doctor.Id;

            var patient = await _unitOfWork.Patients.GetByIdAsync(dto.PatientId);
            if (patient == null)
                return BadRequest(new { message = "Patient not found" });

            var record = new MedicalRecord
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                VisitDate = dto.VisitDate,
                Diagnosis = dto.Diagnosis,
                Treatment = dto.Treatment,
                Prescription = dto.Prescription ?? string.Empty
            };

            await _unitOfWork.MedicalRecords.AddAsync(record);
            await _unitOfWork.SaveAsync();

            var recordDTO = new MedicalRecordDTO
            {
                Id = record.Id,
                PatientId = record.PatientId,
                PatientName = patient.FullName,
                DoctorId = record.DoctorId,
                DoctorName = doctor.FullName,
                VisitDate = record.VisitDate,
                Diagnosis = record.Diagnosis,
                Treatment = record.Treatment,
                Prescription = record.Prescription,
                CreatedAt = record.CreatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = record.Id }, recordDTO);
        }

        [Authorize(Roles = "Doctor,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalRecordDTO dto)
        {
            var record = await _unitOfWork.MedicalRecords.GetByIdAsync(id);

            if (record == null)
                return NotFound(new { message = "Medical record not found" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userRole == "Doctor")
            {
                var doctor = await _unitOfWork.Doctors.FirstOrDefaultAsync(d => d.ApplicationUserId == userId);
                if (doctor == null || record.DoctorId != doctor.Id)
                    return Forbid();
            }

            if (dto.VisitDate.HasValue)
                record.VisitDate = dto.VisitDate.Value;

            if (!string.IsNullOrEmpty(dto.Diagnosis))
                record.Diagnosis = dto.Diagnosis;

            if (!string.IsNullOrEmpty(dto.Treatment))
                record.Treatment = dto.Treatment;

            if (dto.Prescription != null)
                record.Prescription = dto.Prescription;

            _unitOfWork.MedicalRecords.Update(record);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _unitOfWork.MedicalRecords.GetByIdAsync(id);

            if (record == null)
                return NotFound(new { message = "Medical record not found" });

            _unitOfWork.MedicalRecords.Delete(record);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
