using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ApiRestWorldGaming.Models.Attributes;

namespace ApiRestWorldGaming.Models.Dtos
{
    [EntityName("login_request_dto")]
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
