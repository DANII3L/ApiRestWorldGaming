using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models
{
    [EntityName("torneos")]
    public class Torneos
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }

        public int JuegoId { get; set; }

        public string? Descripcion { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public int MaxParticipantes { get; set; }

        public int MaxJugadores { get; set; }

        public int Titulares { get; set; }

        public int Suplentes { get; set; }

        public string? Premio { get; set; }

        public string? Estado { get; set; }

        public decimal CostoEntrada { get; set; } = 0;

        public string? Imagen { get; set; }

        public string? Reglas { get; set; }

        public int CantidadEquipos { get; set; }

        public string? Dificultad { get; set; }

        public bool IsActive { get; set; } = true;
        public string? CreadorId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
