using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models
{
    public record Holiday
    {
        [Key]
        public DateTime Date { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}