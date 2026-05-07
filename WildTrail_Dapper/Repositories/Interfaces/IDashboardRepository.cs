namespace WildTrail_Dapper.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalReservationsAsync();
        Task<decimal> GetTotalRevenueAsync();
        Task<int> GetTotalCustomersAsync();
        Task<int> GetActiveCampSitesAsync();
        Task<IEnumerable<(string Status, int Count)>> GetReservationsByStatusAsync();
        Task<IEnumerable<(string Month, decimal Revenue)>> GetMonthlyRevenueAsync();
        Task<IEnumerable<(string CampSite, int Count)>> GetTopCampSitesAsync(int top);
    }
}