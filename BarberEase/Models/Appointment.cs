using System.ComponentModel.DataAnnotations;

namespace BarberEase.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int BarberId { get; set; }

        public int ServiceId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = "Pending";

        public Customer Customer { get; set; }

        public Barber Barber { get; set; }

        public Service Service { get; set; }
    }
}