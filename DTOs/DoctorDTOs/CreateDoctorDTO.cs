using System.ComponentModel.DataAnnotations;

namespace FinalProjectAPI.DTOs.DoctorDTOs
{
    public class CreateDoctorDTO
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Required(ErrorMessage = "License number is required")]
        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Consultation fee is required")]
        [Range(0, 10000)]
        public decimal ConsultationFee { get; set; }

        [Required(ErrorMessage = "Working hours are required")]
        [StringLength(100)]
        public string WorkingHours { get; set; } = string.Empty;
    }
}
