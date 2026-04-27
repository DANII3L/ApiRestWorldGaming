using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("jugador_equipo_dto")]
    public class JugadorEquipoDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int EquipoId { get; set; }
        public bool EsCapitan { get; set; }
        public bool EsTitular { get; set; }
        public DateTime? FechaUnion { get; set; }
        public bool IsActive { get; set; }
    }
}
