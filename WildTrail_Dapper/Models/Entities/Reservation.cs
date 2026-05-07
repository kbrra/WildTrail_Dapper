namespace WildTrail_Dapper.Models.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int CampSiteId { get; set; }
        public int GuideId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = null!;

        // JOIN için
        public string CustomerName { get; set; } = null!;
        public string CampSiteName { get; set; } = null!;
        public string GuideName { get; set; } = null!;
    }
}