using System.ComponentModel.DataAnnotations;

namespace ApiRestWorldGaming.Models.Dtos
{
    /// <summary>
    /// Modelo para peticiones dinámicas con estructura clara y legible
    /// </summary>
    public class DynamicRequestDto
    {
        [Required]
        public string EntityType { get; set; } = string.Empty;

        public object? Parameters { get; set; }
        public object? Data { get; set; }
        public string Operation { get; set; } = "select";
        
        // Parámetros de paginación explícitos
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? Filter { get; set; }
    }


} 
