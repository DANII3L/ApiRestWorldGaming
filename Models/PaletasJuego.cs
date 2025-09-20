using System.ComponentModel.DataAnnotations;
using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models
{
    [EntityName("paletas_juego")]
    public class PaletasJuego
    {
        public int Id { get; set; }

        [Required]
        public int JuegoId { get; set; }

        [Required]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "El color primario debe tener exactamente 7 caracteres (#RRGGBB)")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "El color primario debe estar en formato hexadecimal (#RRGGBB)")]
        public string PrimaryColor { get; set; } = string.Empty;

        [Required]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "El color secundario debe tener exactamente 7 caracteres (#RRGGBB)")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "El color secundario debe estar en formato hexadecimal (#RRGGBB)")]
        public string SecondaryColor { get; set; } = string.Empty;

        [Required]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "El color terciario debe tener exactamente 7 caracteres (#RRGGBB)")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "El color terciario debe estar en formato hexadecimal (#RRGGBB)")]
        public string TertiaryColor { get; set; } = string.Empty;

        [Required]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "El color de acento debe tener exactamente 7 caracteres (#RRGGBB)")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "El color de acento debe estar en formato hexadecimal (#RRGGBB)")]
        public string AccentColor { get; set; } = string.Empty;

        [Required]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "El color claro debe tener exactamente 7 caracteres (#RRGGBB)")]
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "El color claro debe estar en formato hexadecimal (#RRGGBB)")]
        public string LightColor { get; set; } = string.Empty;
    }
}
