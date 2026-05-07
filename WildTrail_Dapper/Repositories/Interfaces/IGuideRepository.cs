using WildTrail_Dapper.Models.Entities;

namespace WildTrail_Dapper.Repositories.Interfaces
{
    public interface IGuideRepository
    {
        Task<IEnumerable<Guide>> GetAllAsync();
        Task<Guide?> GetByIdAsync(int id);
        Task AddAsync(Guide guide);
        Task UpdateAsync(Guide guide);
        Task DeleteAsync(int id);
    }
}