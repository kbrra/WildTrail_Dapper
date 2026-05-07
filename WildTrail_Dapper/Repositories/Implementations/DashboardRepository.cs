using Dapper;
using System.Data.SqlClient;
using WildTrail_Dapper.Data;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Repositories.Implementations
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DbConnectionFactory _db;
        public DashboardRepository(DbConnectionFactory db) => _db = db;

        public async Task<int> GetTotalReservationsAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Reservations");
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<decimal>(
                "SELECT ISNULL(SUM(TotalPrice), 0) FROM Reservations");
        }

        public async Task<int> GetTotalCustomersAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Customers");
        }

        public async Task<int> GetActiveCampSitesAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM CampSites");
        }

        public async Task<IEnumerable<(string Status, int Count)>> GetReservationsByStatusAsync()
        {
            using var conn = _db.CreateConnection();
            var sql = @"
                SELECT Status, COUNT(*) AS Count
                FROM Reservations
                GROUP BY Status";
            var rows = await conn.QueryAsync(sql);
            return rows.Select(r => ((string)r.Status, (int)r.Count));
        }

        public async Task<IEnumerable<(string Month, decimal Revenue)>> GetMonthlyRevenueAsync()
        {
            using var conn = _db.CreateConnection();
            var sql = @"
        SELECT TOP 12
            CAST(YEAR(StartDate) AS VARCHAR) + '-' + 
            RIGHT('0' + CAST(MONTH(StartDate) AS VARCHAR), 2) AS Month,
            SUM(TotalPrice) AS Revenue
        FROM Reservations
        GROUP BY YEAR(StartDate), MONTH(StartDate)
        ORDER BY YEAR(StartDate) DESC, MONTH(StartDate) DESC";
            var rows = await conn.QueryAsync(sql);
            return rows.Select(r => ((string)r.Month, (decimal)r.Revenue));
        }

        public async Task<IEnumerable<(string CampSite, int Count)>> GetTopCampSitesAsync(int top)
        {
            using var conn = _db.CreateConnection();
            var sql = $@"
                SELECT TOP {top}
                    cs.Name  AS CampSite,
                    COUNT(*) AS Count
                FROM Reservations r
                INNER JOIN CampSites cs ON cs.Id = r.CampSiteId
                GROUP BY cs.Name
                ORDER BY Count DESC";
            var rows = await conn.QueryAsync(sql);
            return rows.Select(r => ((string)r.CampSite, (int)r.Count));
        }
    }
}