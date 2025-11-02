using System.ComponentModel.DataAnnotations;

namespace FinalProjectAPI.DTOs.MedicalRecordDTOs
{
    public class UpdateMedicalRecordDTO
    {
        [DataType(DataType.DateTime)]
        public DateTime? VisitDate { get; set; }

        [StringLength(500)]
        public string? Diagnosis { get; set; }

        [StringLength(1000)]
        public string? Treatment { get; set; }

        [StringLength(1000)]
        public string? Prescription { get; set; }
    }
}
