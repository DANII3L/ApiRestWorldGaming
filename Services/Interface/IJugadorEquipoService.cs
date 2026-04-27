using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IJugadorEquipoService
    {
        Task<PagedResult<JugadorEquipoDto>> GetAllAsync();
        Task<JugadorEquipoDto?> GetByIdAsync(int id);
        Task<PagedResult<JugadorEquipoDto>> GetByEquipoIdAsync(int equipoId);
        Task<PagedResult<JugadorEquipoDto>> GetByUsuarioIdAsync(int usuarioId);
        Task<JugadorEquipo> CreateAsync(JugadorEquipo jugadorEquipo);
        Task<JugadorEquipo> UpdateAsync(int id, JugadorEquipo jugadorEquipo);
        Task<bool> DeleteAsync(int id);
        Task<bool> RemoveJugadorFromEquipoAsync(int usuarioId, int equipoId);
        Task<bool> SetCapitanAsync(int id, bool esCapitan);
        Task<bool> SetTitularAsync(int id, bool esTitular);
    }
}

