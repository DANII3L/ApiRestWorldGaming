using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IJuegosService
    {
        Task<PagedResult<JuegosResponse>> GetAllAsync();
        Task<Juegos> CreateAsync(Juegos juego);
        Task<Juegos> UpdateAsync(int id, Juegos juego);
        Task<bool> DeleteAsync(int id);
        Task<JuegosResponse?> GetByIdAsync(int id);
    }
}
