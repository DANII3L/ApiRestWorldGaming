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
        
        /// <summary>
        /// Inicio de sesión genérico con proveedores externos (Google, Steam, etc.)
        /// Detecta automáticamente el tipo de proveedor basado en el formato del token/ID
        /// </summary>
        /// <param name="providerTokenOrId">Token o ID del proveedor externo</param>
        /// <param name="providerType">Tipo de proveedor (opcional, se detecta automáticamente si no se proporciona). Valores: "Google", "Steam"</param>
        /// <param name="ipAddress">IP pública del usuario</param>
        /// <returns>Token JWT y usuario si es exitoso</returns>
        Task<(bool success, string? token, Usuarios? user)> LoginExternalAsync(string providerTokenOrId, string? providerType = null, string? ipAddress = null);
    }
}
