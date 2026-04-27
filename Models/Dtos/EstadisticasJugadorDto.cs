using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("estadisticas_jugador_dto")]
    public class EstadisticasJugadorDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public decimal WinRate { get; set; }
        public int GamesPlayed { get; set; }
        public string? BestGame { get; set; }
        public int Streak { get; set; }
        public string Tier { get; set; }
        public int Points { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
        public int ExperienceToNext { get; set; }
        public int TotalPoints { get; set; }
    }
}

