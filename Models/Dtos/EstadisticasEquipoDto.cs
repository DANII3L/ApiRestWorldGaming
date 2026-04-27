using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("estadisticas_equipo_dto")]
    public class EstadisticasEquipoDto
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public int TotalMatches { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public string? Rank { get; set; }
        public string Tier { get; set; }
        public int Points { get; set; }
    }
}









