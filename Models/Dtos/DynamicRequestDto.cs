using System.ComponentModel.DataAnnotations;
using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    /// <summary>
    /// Modelo para peticiones dinámicas con estructura clara y legible
    /// </summary>
    [EntityName("dynamic_request_dto")]
    public class DynamicRequestDto
    {
        [Required]
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
        /// Sufijo opcional para el nombre del procedimiento almacenado.
        /// Si se especifica, se concatenará al EntityType para formar el nombre del procedimiento.
        /// Ejemplo: EntityType="paletas_juego" + ProcedureSuffix="_response" = "paletas_juego_response"
        /// </summary>
        public string? ProcedureSuffix { get; set; }

        public object? Parameters { get; set; }
        public object? Data { get; set; }
        public string Operation { get; set; } = "select";
        
        // Parámetros de paginación explícitos
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? Filter { get; set; }
    }


} 
