namespace BarberEase.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string ActionName { get; set; }

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}