using Dapper;
using WildTrail_Dapper.Data;
using WildTrail_Dapper.Models.Entities;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DbConnectionFactory _db;
        public CustomerRepository(DbConnectionFactory db) => _db = db;

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Customer>(@"
        SELECT TOP 1000 *
        FROM Customers WITH (NOLOCK)
        ORDER BY Id");
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Customer>(
                "SELECT * FROM Customers WHERE Id = @Id", new { Id = id });
        }

        public async Task AddAsync(Customer c)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO Customers (FullName, Email, Phone, City, BirthDate)
                VALUES (@FullName, @Email, @Phone, @City, @BirthDate)", c);
        }

        public async Task UpdateAsync(Customer c)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Customers SET
                    FullName = @FullName, Email = @Email,
                    Phone = @Phone, City = @City, BirthDate = @BirthDate
                WHERE Id = @Id", c);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            await conn.ExecuteAsync(
                "DELETE FROM Customers WHERE Id = @Id", new { Id = id });
        }
    }
}