using Dapper;
using WildTrail_Dapper.Data;
using WildTrail_Dapper.Models.Entities;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Repositories.Implementations
{
    public class EquipmentRepository : IEquipmentRepository
    {
        private readonly DbConnectionFactory _db;
        public EquipmentRepository(DbConnectionFactory db) => _db = db;

        public async Task<IEnumerable<Equipment>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Equipment>(
                "SELECT * FROM Equipment WITH (NOLOCK) ORDER BY Id");
        }

        public async Task<Equipment?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Equipment>(
                "SELECT * FROM Equipment WHERE Id = @Id", new { Id = id });
        }

        public async Task AddAsync(Equipment e)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO Equipment (Name, Category, DailyRentFee, StockQuantity)
                VALUES (@Name, @Category, @DailyRentFee, @StockQuantity)", e);
        }

        public async Task UpdateAsync(Equipment e)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Equipment SET
                    Name = @Name, Category = @Category,
                    DailyRentFee = @DailyRentFee, StockQuantity = @StockQuantity
                WHERE Id = @Id", e);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(
                "DELETE FROM Equipment WHERE Id = @Id", new { Id = id });
        }
    }
}