using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("torneos_response")]
    public class TorneosResponse : Torneos
    {
        public string JuegoNombre { get; set; } = string.Empty;
    }
}