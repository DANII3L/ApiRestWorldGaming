using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface ICategoriasJuegosService
    {
        Task<PagedResult<CategoriasJuegos>> GetAllAsync();
        Task<CategoriasJuegos> CreateAsync(CategoriasJuegos categoria);
        Task<CategoriasJuegos> UpdateAsync(int id, CategoriasJuegos categoria);
        Task<bool> DeleteAsync(int id);
    }
}
