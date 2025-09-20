using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IPaletasJuegoService
    {
        Task<PaletasJuego> CreateAsync(PaletasJuego paleta);
        Task<bool> CreateAsync(List<PaletasJuego> paletas);
        Task<bool> UpdateAsync(int id, PaletasJuego paletas);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<PaletasJuegoResponse>> GetAllAsync();
    }
}
