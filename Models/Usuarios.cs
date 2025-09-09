namespace ApiRestWorldGaming.Models
{
    public class Usuarios
    {
        public int Id { get; set; }
        public int EntidadId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Identificacion { get; set; }
        public string? Avatar { get; set; }
        public string? IpPublica { get; set; }
        public string Rol { get; set; } = "Usuario";
        public bool IsActive { get; set; } = true;
        public bool IsBanned { get; set; } = false;
        public DateTime? FechaBan { get; set; }
        public string? MotivoBan { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}