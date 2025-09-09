using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Interface
{
    public interface IAuth
    {
        Task<(bool success, string? token, Usuarios? user)> LoginAsync(LoginRequestDto loginRequestDto);
        Task<bool> RegistrarAsync(Usuarios usuario);
        Task<bool> CambiarPasswordAsync(int entidadId, string passwordActual, string passwordNuevo);
        Task<bool> RecuperarPasswordAsync(string correo);
    }
}
