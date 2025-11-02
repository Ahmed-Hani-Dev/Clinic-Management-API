using System.ComponentModel.DataAnnotations;

namespace FinalProjectAPI.DTOs.DoctorDTOs
{
    public class UpdateDoctorDTO
    {
        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Specialization { get; set; }

        [Range(0, 10000)]
        public decimal? ConsultationFee { get; set; }

        [StringLength(100)]
        public string? WorkingHours { get; set; }
    }
}
