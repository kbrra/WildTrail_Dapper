namespace WildTrail_Dapper.Models.Entities
{
    public class ReservationEquipment
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int EquipmentId { get; set; }
        public int Quantity { get; set; }
        public string EquipmentName { get; set; } = null!; // JOIN için
    }
}