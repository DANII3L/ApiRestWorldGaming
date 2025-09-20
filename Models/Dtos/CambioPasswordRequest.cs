using ApiRestWorldGaming.Models.Attributes;

/// <summary>
/// Clase para el cambio de contraseña
/// </summary>
namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("cambio_password_request")]
    public class CambioPasswordRequest
    {
        /// <summary>
        /// Contraseña actual
        /// </summary>
        public required string PasswordActual { get; set; }

        /// <summary>
        /// Contraseña nueva
        /// </summary>
        public required string PasswordNuevo { get; set; }
    }
}