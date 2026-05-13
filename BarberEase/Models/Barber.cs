using System.ComponentModel.DataAnnotations;

namespace BarberEase.Models
{
    public class Barber
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Specialty { get; set; }

        [StringLength(255)]
        public string ImagePath { get; set; }

        [Required]
        public bool IsAvailable { get; set; } = true;

        [Phone]
        public string ContactNumber { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Appointment>? Appointments { get; set; }
    }
}