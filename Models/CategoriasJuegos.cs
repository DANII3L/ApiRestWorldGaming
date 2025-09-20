using System.ComponentModel.DataAnnotations;
using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models
{
    [EntityName("categorias_juegos")]
    public class CategoriasJuegos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "La descripción no puede exceder 200 caracteres")]
        public string? Descripcion { get; set; }

        [StringLength(7, ErrorMessage = "El color debe tener máximo 7 caracteres (formato hexadecimal)")]
        public string? Color { get; set; }
    }
}
