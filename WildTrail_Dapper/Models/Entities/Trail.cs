namespace WildTrail_Dapper.Models.Entities
{
    public class Trail
    {
        public int Id { get; set; }
        public int CampSiteId { get; set; }
        public string Name { get; set; } = null!;
        public decimal LengthKm { get; set; }
        public string Difficulty { get; set; } = null!;
        public int ElevationGain { get; set; }
        public string CampSiteName { get; set; } = null!; // JOIN için
    }
}