namespace WildTrail_Dapper.Models.Entities
{
    public class Guide
    {
        public int Id { get; set; }
        public int RegionId { get; set; }
        public string FullName { get; set; } = null!;
        public int ExperienceYears { get; set; }
        public string CertificateNo { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string RegionName { get; set; } = null!; // JOIN için
    }
}