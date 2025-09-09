using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IEquipoService
    {
        Task<IEnumerable<Equipo>> GetAllAsync();
        Task<Equipo> GetByIdAsync(int id);
        Task<Equipo> CreateAsync(Equipo equipoDto);
        Task<Equipo> UpdateAsync(int id, Equipo equipoDto);
        Task DeleteAsync(int id);
    }
}