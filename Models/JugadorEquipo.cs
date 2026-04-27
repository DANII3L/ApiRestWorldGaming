using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models
{
    [EntityName("jugador_equipo")]
    public class JugadorEquipo
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int EquipoId { get; set; }
        public bool EsCapitan { get; set; } = false;
        public bool EsTitular { get; set; } = false;
        public DateTime? FechaUnion { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
