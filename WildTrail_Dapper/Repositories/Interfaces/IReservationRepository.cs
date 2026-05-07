using WildTrail_Dapper.Models.Entities;

namespace WildTrail_Dapper.Repositories.Interfaces
{
    public interface IReservationRepository
    {
        // Dashboard
        Task<int> GetTotalCountAsync();
        Task<decimal> GetTotalRevenueAsync();
        Task<IEnumerable<Reservation>> GetRecentAsync(int count);

        // Listeleme + Filtreleme + Paging
        Task<IEnumerable<Reservation>> GetPagedAsync(
            int page, int pageSize,
            string? customerName, string? status,
            string? campSiteName, DateTime? startDate, DateTime? endDate);
        Task<int> GetFilteredCountAsync(
            string? customerName, string? status,
            string? campSiteName, DateTime? startDate, DateTime? endDate);

        // CRUD
        Task<Reservation?> GetByIdAsync(int id);
        Task AddAsync(Reservation reservation);
        Task UpdateAsync(Reservation reservation);
        Task DeleteAsync(int id);
    }
}