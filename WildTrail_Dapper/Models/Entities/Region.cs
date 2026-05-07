namespace WildTrail_Dapper.Models.Entities
{
    public class Region
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string Climate { get; set; } = null!;
    }
}