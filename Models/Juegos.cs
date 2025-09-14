using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiRestWorldGaming.Models
{
    public class Juegos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del juego es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? Descripcion { get; set; }

        [StringLength(50, ErrorMessage = "La categoría no puede exceder 50 caracteres")]
        public string? Categoria { get; set; }

        [StringLength(50, ErrorMessage = "La dificultad no puede exceder 50 caracteres")]
        public string? Dificultad { get; set; }

        [Required(ErrorMessage = "El número máximo de jugadores es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El número máximo de jugadores debe ser mayor a 0")]
        public int MaxJugadores { get; set; }

        [Required(ErrorMessage = "El número de titulares es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El número de titulares debe ser mayor a 0")]
        public int Titulares { get; set; }

        [Required(ErrorMessage = "El número de suplentes es obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El número de suplentes no puede ser negativo")]
        public int Suplentes { get; set; }

        [StringLength(500, ErrorMessage = "La URL del icono no puede exceder 500 caracteres")]
        public string? Icon { get; set; }

        [StringLength(500, ErrorMessage = "La URL del logo no puede exceder 500 caracteres")]
        public string? Logo { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public List<PaletasJuego>? PaletasJuego { get; set; }
    }
}
