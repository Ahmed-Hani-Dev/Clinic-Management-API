using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProjectAPI.Models
{
   
        [Table("MedicalRecords")]
        public class MedicalRecord : BaseEntity
        {
            [Required(ErrorMessage = "Patient is required")]
            [ForeignKey("Patient")]
            [Display(Name = "Patient")]
            public int PatientId { get; set; }

            [Required(ErrorMessage = "Doctor is required")]
            [ForeignKey("Doctor")]
            [Display(Name = "Doctor")]
            public int DoctorId { get; set; }

            [Required(ErrorMessage = "Visit date is required")]
            [DataType(DataType.DateTime)]
            [Display(Name = "Visit Date")]
            public DateTime VisitDate { get; set; }

            [Required(ErrorMessage = "Diagnosis is required")]
            [StringLength(500, ErrorMessage = "Diagnosis cannot exceed 500 characters")]
            public string Diagnosis { get; set; } = string.Empty;

            [Required(ErrorMessage = "Treatment is required")]
            [StringLength(1000, ErrorMessage = "Treatment cannot exceed 1000 characters")]
            public string Treatment { get; set; } = string.Empty;

            [StringLength(1000, ErrorMessage = "Prescription cannot exceed 1000 characters")]
            public string Prescription { get; set; } = string.Empty;

            // Navigation Properties
            public virtual Patient Patient { get; set; } = null!;
            public virtual Doctor Doctor { get; set; } = null!;
        }   
   
}
