using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface ITorneosService
    {
        Task<PagedResult<Torneos>> GetAllAsync();
        Task<Torneos> CreateAsync(Torneos torneo);
        Task<Torneos> UpdateAsync(Torneos torneo);
        Task<bool> DeleteAsync(int id);
    }
}
