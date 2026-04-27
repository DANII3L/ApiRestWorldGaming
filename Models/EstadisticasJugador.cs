using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models
{
    [EntityName("estadisticas_jugador")]
    public class EstadisticasJugador
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int Kills { get; set; } = 0;
        public int Deaths { get; set; } = 0;
        public int Assists { get; set; } = 0;
        public decimal WinRate { get; set; } = 0;
        public int GamesPlayed { get; set; } = 0;
        public string? BestGame { get; set; }
        public int Streak { get; set; } = 0;
        public string Tier { get; set; } = "bronze";
        public int Points { get; set; } = 0;
        public int Level { get; set; } = 1;
        public int Experience { get; set; } = 0;
        public int ExperienceToNext { get; set; } = 100;
        public int TotalPoints { get; set; } = 0;
    }
}
