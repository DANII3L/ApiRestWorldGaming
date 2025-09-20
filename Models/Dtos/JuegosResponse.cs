using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("juegos_response")]
    public class JuegosResponse : Juegos
    {

        public string PrimaryColor { get; set; }
        public string SecondaryColor { get; set; }
        public string TertiaryColor { get; set; }
        public string AccentColor { get; set; }
        public string LightColor { get; set; }
        public string CategoriaNombre { get; set; }
    }
}