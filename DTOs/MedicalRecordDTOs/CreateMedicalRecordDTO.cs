using System.ComponentModel.DataAnnotations;

namespace FinalProjectAPI.DTOs.MedicalRecordDTOs
{
    public class CreateMedicalRecordDTO
    {
        [Required(ErrorMessage = "Patient ID is required")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Doctor ID is required")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Visit date is required")]
        [DataType(DataType.DateTime)]
        public DateTime VisitDate { get; set; }

        [Required(ErrorMessage = "Diagnosis is required")]
        [StringLength(500)]
        public string Diagnosis { get; set; } = string.Empty;

        [Required(ErrorMessage = "Treatment is required")]
        [StringLength(1000)]
        public string Treatment { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Prescription { get; set; }
    }
}
