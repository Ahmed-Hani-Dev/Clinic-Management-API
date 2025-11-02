using System.ComponentModel.DataAnnotations;

namespace FinalProjectAPI.DTOs.PatientDTOs
{
    public class UpdatePatientDTO
    {
        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [RegularExpression("Male|Female")]
        public string? Gender { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }
    }
}
