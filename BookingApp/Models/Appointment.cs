using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models
{
    public record Appointment
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CustomerName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
        public DateTime AllocatedDate { get; set; }
        public int TokenNumber { get; set; }
        public string Status { get; set; } = "CONFIRMED";
    }
}