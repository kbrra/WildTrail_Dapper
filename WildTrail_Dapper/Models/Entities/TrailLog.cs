namespace WildTrail_Dapper.Models.Entities
{
    public class TrailLog
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int TrailId { get; set; }
        public int DurationMinutes { get; set; }
        public DateTime CompletedAt { get; set; }
        public int Rating { get; set; }
        public string TrailName { get; set; } = null!; // JOIN için
    }
}
