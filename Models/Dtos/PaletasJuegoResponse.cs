using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("paletas_juego_response")]
    public class PaletasJuegoResponse : PaletasJuego
    {
        public string NombreJuego { get; set; }
    }
}
