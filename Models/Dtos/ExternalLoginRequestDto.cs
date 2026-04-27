using System.ComponentModel.DataAnnotations;

namespace ApiRestWorldGaming.Models.Dtos
{
    public class ExternalLoginRequestDto
    {
        /// <summary>
        /// Token o ID del usuario del proveedor externo.
        /// </summary>
        [Required(ErrorMessage = "El token o ID del proveedor es requerido")]
        public string ProviderTokenOrId { get; set; } = string.Empty;

        /// <summary>
        /// Tipo de proveedor (opcional, se detecta automáticamente si no se proporciona)
        /// Valores posibles: "Google", "Steam"
        /// Si no se proporciona, se detecta automáticamente según el formato del ProviderTokenOrId
        /// </summary>
        public string? ProviderType { get; set; }
    }
}

