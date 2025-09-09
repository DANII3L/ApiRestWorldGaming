using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiRestWorldGaming.Models.Dtos
{
    public class LoginRequestDto
    {
        [Required]
        [EmailAddress]
        [JsonPropertyName("email")]
        public string Correo { get; set; }

        [Required]
        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
} 
