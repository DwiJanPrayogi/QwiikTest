using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models
{
    public record AgencyConfig
    {
        [Key]
        public int Id { get; set; } // Singleton, usually ID=1
        public int MaxAppointmentsPerDay { get; set; }
    }
}