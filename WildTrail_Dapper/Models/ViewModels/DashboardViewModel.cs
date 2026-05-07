namespace WildTrail_Dapper.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalReservations { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalCampSites { get; set; }

        public List<(string Status, int Count)> ReservationsByStatus { get; set; } = new();
        public List<(string Month, decimal Revenue)> MonthlyRevenue { get; set; } = new();
        public List<(string CampSite, int Count)> TopCampSites { get; set; } = new();
    }
}