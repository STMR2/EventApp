namespace EventApp.Shared.Models
{
    public class Participant
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now;
        public string? RegisteredByUserName { get; set; }
    }
}