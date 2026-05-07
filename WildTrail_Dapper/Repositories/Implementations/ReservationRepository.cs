using Dapper;
using WildTrail_Dapper.Data;
using WildTrail_Dapper.Models.Entities;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Repositories.Implementations
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly DbConnectionFactory _db;
        public ReservationRepository(DbConnectionFactory db) => _db = db;

        public async Task<int> GetTotalCountAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Reservations");
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<decimal>("SELECT ISNULL(SUM(TotalPrice),0) FROM Reservations");
        }

        public async Task<IEnumerable<Reservation>> GetRecentAsync(int count)
        {
            using var conn = _db.CreateConnection();
            var sql = $@"
                SELECT TOP {count}
                    r.Id, r.CustomerId, r.CampSiteId, r.GuideId,
                    r.StartDate, r.EndDate, r.TotalPrice, r.Status,
                    c.FullName AS CustomerName,
                    cs.Name   AS CampSiteName,
                    g.FullName AS GuideName
                FROM Reservations r
                INNER JOIN Customers  c  ON c.Id  = r.CustomerId
                INNER JOIN CampSites  cs ON cs.Id = r.CampSiteId
                INNER JOIN Guides     g  ON g.Id  = r.GuideId
                ORDER BY r.Id DESC";
            return await conn.QueryAsync<Reservation>(sql);
        }

        public async Task<IEnumerable<Reservation>> GetPagedAsync(
    int page, int pageSize,
    string? customerName, string? status,
    string? campSiteName, DateTime? startDate, DateTime? endDate)
        {
            using var conn = _db.CreateConnection();
            var sql = @"
        SELECT
            r.Id, r.CustomerId, r.CampSiteId, r.GuideId,
            r.StartDate, r.EndDate, r.TotalPrice, r.Status,
            c.FullName AS CustomerName,
            cs.Name   AS CampSiteName,
            g.FullName AS GuideName
        FROM Reservations r WITH (NOLOCK)
        INNER JOIN Customers  c  WITH (NOLOCK) ON c.Id  = r.CustomerId
        INNER JOIN CampSites  cs WITH (NOLOCK) ON cs.Id = r.CampSiteId
        INNER JOIN Guides     g  WITH (NOLOCK) ON g.Id  = r.GuideId
        WHERE 1=1
          AND (@CustomerName IS NULL OR c.FullName  LIKE '%' + @CustomerName + '%')
          AND (@Status       IS NULL OR r.Status     = @Status)
          AND (@CampSiteName IS NULL OR cs.Name     LIKE '%' + @CampSiteName + '%')
          AND (@StartDate    IS NULL OR r.StartDate >= @StartDate)
          AND (@EndDate      IS NULL OR r.EndDate   <= @EndDate)
      ORDER BY r.Id DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var cmd = new CommandDefinition(sql, new
            {
                CustomerName = string.IsNullOrWhiteSpace(customerName) ? null : customerName,
                Status = string.IsNullOrWhiteSpace(status) ? null : status,
                CampSiteName = string.IsNullOrWhiteSpace(campSiteName) ? null : campSiteName,
                StartDate = startDate,
                EndDate = endDate,
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            }, commandTimeout: 120);

            return await conn.QueryAsync<Reservation>(cmd);
        }

        public async Task<int> GetFilteredCountAsync(
    string? customerName, string? status,
    string? campSiteName, DateTime? startDate, DateTime? endDate)
        {
            using var conn = _db.CreateConnection();

            // Filtre yoksa direkt hızlı say
            if (string.IsNullOrWhiteSpace(customerName) &&
                string.IsNullOrWhiteSpace(status) &&
                string.IsNullOrWhiteSpace(campSiteName) &&
                startDate == null && endDate == null)
            {
                return await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM Reservations WITH (NOLOCK)");
            }

            var sql = @"
        SELECT COUNT(*)
        FROM Reservations r WITH (NOLOCK)
        INNER JOIN Customers  c  WITH (NOLOCK) ON c.Id  = r.CustomerId
        INNER JOIN CampSites  cs WITH (NOLOCK) ON cs.Id = r.CampSiteId
        WHERE 1=1
          AND (@CustomerName IS NULL OR c.FullName LIKE '%' + @CustomerName + '%')
          AND (@Status       IS NULL OR r.Status    = @Status)
          AND (@CampSiteName IS NULL OR cs.Name    LIKE '%' + @CampSiteName + '%')
          AND (@StartDate    IS NULL OR r.StartDate >= @StartDate)
          AND (@EndDate      IS NULL OR r.EndDate   <= @EndDate)";

            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                CustomerName = string.IsNullOrWhiteSpace(customerName) ? null : customerName,
                Status = string.IsNullOrWhiteSpace(status) ? null : status,
                CampSiteName = string.IsNullOrWhiteSpace(campSiteName) ? null : campSiteName,
                StartDate = startDate,
                EndDate = endDate
            });
        }
        public async Task<Reservation?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            var sql = @"
                SELECT r.*, c.FullName AS CustomerName,
                       cs.Name AS CampSiteName, g.FullName AS GuideName
                FROM Reservations r
                INNER JOIN Customers c  ON c.Id  = r.CustomerId
                INNER JOIN CampSites cs ON cs.Id = r.CampSiteId
                INNER JOIN Guides    g  ON g.Id  = r.GuideId
                WHERE r.Id = @Id";
            return await conn.QueryFirstOrDefaultAsync<Reservation>(sql, new { Id = id });
        }

        public async Task AddAsync(Reservation r)
        {
            using var conn = _db.CreateConnection();
            var sql = @"
                INSERT INTO Reservations
                    (CustomerId, CampSiteId, GuideId, StartDate, EndDate, TotalPrice, Status)
                VALUES
                    (@CustomerId, @CampSiteId, @GuideId, @StartDate, @EndDate, @TotalPrice, @Status)";
            await conn.ExecuteAsync(sql, r);
        }

        public async Task UpdateAsync(Reservation r)
        {
            using var conn = _db.CreateConnection();
            var sql = @"
                UPDATE Reservations SET
                    CustomerId = @CustomerId, CampSiteId = @CampSiteId,
                    GuideId    = @GuideId,    StartDate  = @StartDate,
                    EndDate    = @EndDate,    TotalPrice = @TotalPrice,
                    Status     = @Status
                WHERE Id = @Id";
            await conn.ExecuteAsync(sql, r);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync("DELETE FROM Reservations WHERE Id = @Id", new { Id = id });
        }
    }
}