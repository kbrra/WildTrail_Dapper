namespace WildTrail_Dapper.Models.Entities
{
    public class CampSite
    {
        public int Id { get; set; }
        public int RegionId { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Facilities { get; set; } = null!;
        public string RegionName { get; set; } = null!; // JOIN için
    }
}