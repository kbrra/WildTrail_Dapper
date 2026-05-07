using Dapper;
using WildTrail_Dapper.Data;
using WildTrail_Dapper.Models.Entities;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Repositories.Implementations
{
    public class CampSiteRepository : ICampSiteRepository
    {
        private readonly DbConnectionFactory _db;
        public CampSiteRepository(DbConnectionFactory db) => _db = db;

        public async Task<IEnumerable<CampSite>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<CampSite>(@"
        SELECT cs.*, r.Name AS RegionName
        FROM CampSites cs WITH (NOLOCK)
        INNER JOIN Regions r ON r.Id = cs.RegionId
        ORDER BY cs.Id");
        }

        public async Task<CampSite?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<CampSite>(
                "SELECT * FROM CampSites WHERE Id = @Id", new { Id = id });
        }

        public async Task AddAsync(CampSite c)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO CampSites (RegionId, Name, Capacity, PricePerNight, Facilities)
                VALUES (@RegionId, @Name, @Capacity, @PricePerNight, @Facilities)", c);
        }

        public async Task UpdateAsync(CampSite c)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE CampSites SET
                    RegionId = @RegionId, Name = @Name,
                    Capacity = @Capacity, PricePerNight = @PricePerNight,
                    Facilities = @Facilities
                WHERE Id = @Id", c);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(
                "DELETE FROM CampSites WHERE Id = @Id", new { Id = id });
        }
    }
}