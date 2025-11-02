using System.ComponentModel.DataAnnotations;

namespace FinalProjectAPI.DTOs.AppointmentDTOs
{
    public class UpdateAppointmentDTO
    {
        [DataType(DataType.DateTime)]
        public DateTime? AppointmentDate { get; set; }

        [RegularExpression("Scheduled|Completed|Cancelled")]
        public string? Status { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
