using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models
{
    [EntityName("estadisticas_equipo")]
    public class EstadisticasEquipo
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public int TotalMatches { get; set; } = 0;
        public int Wins { get; set; } = 0;
        public int Losses { get; set; } = 0;
        public string? Rank { get; set; }
        public string Tier { get; set; } = "bronze";
        public int Points { get; set; } = 0;
    }
}







