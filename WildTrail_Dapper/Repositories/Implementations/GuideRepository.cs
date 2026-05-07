using Dapper;
using WildTrail_Dapper.Data;
using WildTrail_Dapper.Models.Entities;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Repositories.Implementations
{
    public class GuideRepository : IGuideRepository
    {
        private readonly DbConnectionFactory _db;
        public GuideRepository(DbConnectionFactory db) => _db = db;

        public async Task<IEnumerable<Guide>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Guide>(@"
        SELECT g.*, r.Name AS RegionName
        FROM Guides g WITH (NOLOCK)
        INNER JOIN Regions r ON r.Id = g.RegionId
        ORDER BY g.Id");
        }

        public async Task<Guide?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Guide>(
                "SELECT * FROM Guides WHERE Id = @Id", new { Id = id });
        }

        public async Task AddAsync(Guide g)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO Guides (RegionId, FullName, ExperienceYears, CertificateNo, Phone)
                VALUES (@RegionId, @FullName, @ExperienceYears, @CertificateNo, @Phone)", g);
        }

        public async Task UpdateAsync(Guide g)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Guides SET
                    FullName = @FullName, ExperienceYears = @ExperienceYears,
                    CertificateNo = @CertificateNo, Phone = @Phone
                WHERE Id = @Id", g);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(
                "DELETE FROM Guides WHERE Id = @Id", new { Id = id });
        }
    }
}