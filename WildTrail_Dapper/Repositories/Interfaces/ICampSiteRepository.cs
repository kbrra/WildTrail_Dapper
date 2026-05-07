using WildTrail_Dapper.Models.Entities;

namespace WildTrail_Dapper.Repositories.Interfaces
{
    public interface ICampSiteRepository
    {
        Task<IEnumerable<CampSite>> GetAllAsync();
        Task<CampSite?> GetByIdAsync(int id);
        Task AddAsync(CampSite campSite);
        Task UpdateAsync(CampSite campSite);
        Task DeleteAsync(int id);
    }
}