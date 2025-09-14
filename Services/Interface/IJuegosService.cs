using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IJuegosService
    {
        Task<Juegos> CreateAsync(Juegos juego);
        Task<Juegos> UpdateAsync(int id, Juegos juego);
        Task<bool> DeleteAsync(int id);
    }
}
