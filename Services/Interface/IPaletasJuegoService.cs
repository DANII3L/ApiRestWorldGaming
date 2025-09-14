using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IPaletasJuegoService
    {
        Task<PaletasJuego> CreateAsync(PaletasJuego paleta);
        Task<bool> CreateAsync(List<PaletasJuego> paletas);
        Task<bool> UpdateAsync(int id, List<PaletasJuego> paletas);
        Task<bool> DeleteAsync(int id);
    }
}
