using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IEquipoService
    {
        Task<PagedResult<EquipoDto>> GetAllAsync();
        Task<EquipoDto?> GetByIdAsync(int id);
        Task<Equipo> CreateAsync(Equipo equipo);
        Task<Equipo> UpdateAsync(int id, Equipo equipo);
        Task<bool> DeleteAsync(int id);
        Task<bool> UsuarioTieneEquipoAsync(int creadorId);
    }   
}