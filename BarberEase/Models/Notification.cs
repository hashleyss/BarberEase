namespace BarberEase.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public string Message { get; set; }

        public bool IsRead { get; set; } = false;
    }
}