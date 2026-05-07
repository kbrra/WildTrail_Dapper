namespace WildTrail_Dapper.Models.Entities
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal DailyRentFee { get; set; }
        public int StockQuantity { get; set; }
    }
}
