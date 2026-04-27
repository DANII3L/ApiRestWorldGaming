using Microsoft.AspNetCore.Http;

namespace ApiRestWorldGaming.Models.Dtos
{
    public class EquipoCreateFormDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Tag { get; set; }
        public int CreadorId { get; set; }
        public bool IsActive { get; set; } = true;
        public IFormFile? Logo { get; set; }
        public IFormFile? Imagen { get; set; }
    }
}
