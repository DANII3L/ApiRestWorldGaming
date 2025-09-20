using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("equipo_dto")]
    public class EquipoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Logo { get; set; }
        public string? Imagen { get; set; }
        public string? Tag { get; set; }
        public int CreadorId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    [EntityName("equipo_create_dto")]
    public class EquipoCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Tag { get; set; }
        public int CreadorId { get; set; }
    }

    [EntityName("equipo_update_dto")]
    public class EquipoUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Logo { get; set; }
        public string? Imagen { get; set; }
        public string? Tag { get; set; }
        public bool? IsActive { get; set; }
    }

    [EntityName("equipo_with_images_dto")]
    public class EquipoWithImagesDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Logo { get; set; }
        public string? Imagen { get; set; }
        public string? Tag { get; set; }
        public int CreadorId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // URLs completas para las imágenes
        public string? LogoUrl { get; set; }
        public string? ImagenUrl { get; set; }
    }
}
