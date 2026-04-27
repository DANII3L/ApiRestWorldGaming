using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface ITorneosService
    {
        Task<PagedResult<Torneos>> GetAllAsync(bool? IsActive, string? Estado, string? JuegoId, string? Nombre, int? CreadorId);
        Task<Torneos?> GetByIdAsync(int id);
        Task<Torneos> CreateAsync(Torneos torneo);
        Task<Torneos> UpdateAsync(Torneos torneo);
        Task<bool> DeleteAsync(int id);
    }
}
