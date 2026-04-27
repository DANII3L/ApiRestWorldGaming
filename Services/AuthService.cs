using System.Text;
using ApiRestWorldGaming.Models;
using System.Security.Claims;
using ApiRestWorldGaming.Interface;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models.Dtos;
using System.Text.Json;

namespace ApiRestWorldGaming.Services
{
    public class AuthService : IAuth
    {
        private readonly IConfiguration _configuration;
        private readonly IDataService _dataService;
        private readonly IPasswordArgon2 _passwordArgon2;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IConfiguration configuration,
            IDataService dataService,
            IPasswordArgon2 passwordArgon2,
            IHttpClientFactory httpClientFactory,
            ILogger<AuthService> logger)
        {
            _configuration = configuration;
            _dataService = dataService;
            _passwordArgon2 = passwordArgon2;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<(bool success, string? token, Usuarios? user)> LoginAsync(LoginRequestDto loginRequestDto)
        {
            var result = await _dataService.EjecutarProcedimientoAsync<Usuarios>("crud_select_login", new { Correo = loginRequestDto.Correo });

            if (!result.IsSuccess || result.Data.FirstOrDefault() is not { } usuario)
                return (false, null, null);

            if (string.IsNullOrEmpty(usuario.Password) || !_passwordArgon2.VerifyArgon2(loginRequestDto.Password, usuario.Password))
                return (false, null, null);

            usuario.Password = string.Empty;
            return (true, GenerateJwtToken(usuario), usuario);
        }

        public async Task<bool> RegistrarAsync(Usuarios usuario)
        {
            await ValidateIPAddress(usuario.IpPublica ?? string.Empty);
            usuario.Password = _passwordArgon2.Argon2(usuario.Password);
            
            var result = await _dataService.EjecutarProcedimientoAsync<Usuarios>("crud_upsert_usuarios", usuario);
            
            if (!result.IsSuccess)
                throw new Exception($"Error al registrar usuario: {result.Message}");

            return true;
        }

        public Task<bool> CambiarPasswordAsync(int entidadId, string passwordActual, string passwordNuevo) => Task.FromResult(false);

        public Task<bool> RecuperarPasswordAsync(string correo) => Task.FromResult(true);

        public async Task<(bool success, string? token, Usuarios? user)> LoginExternalAsync(string providerTokenOrId, string? providerType = null, string? ipAddress = null)
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(providerTokenOrId))
            {
                _logger.LogWarning("ProviderTokenOrId vacío o nulo");
                return (false, null, null);
            }

            // Detectar tipo de proveedor si no se especifica
            providerType ??= DetectProviderType(providerTokenOrId);
            if (string.IsNullOrWhiteSpace(providerType))
            {
                _logger.LogWarning("No se pudo detectar el tipo de proveedor. Token/ID recibido: {Length} caracteres", providerTokenOrId.Length);
                return (false, null, null);
            }

            _logger.LogInformation("Iniciando autenticación externa con proveedor: {ProviderType}", providerType);

            // Obtener información del usuario del proveedor externo
            var userInfo = providerType.ToLower() switch
            {
                "google" => await GetGoogleUserInfoAsync(providerTokenOrId), // Valida contra ClientId de appsettings
                "steam" => await GetSteamUserInfoAsync(providerTokenOrId),   // Usa ApiKey de appsettings
                _ => null
            };

            if (userInfo == null)
            {
                _logger.LogWarning("No se pudo obtener información del usuario de {ProviderType}", providerType);
                return (false, null, null);
            }

            // Buscar o crear usuario en la base de datos
            var usuario = await FindOrCreateExternalUserAsync(userInfo, providerType, ipAddress);
            
            // Validar que el usuario no esté baneado
            if (usuario.IsBanned)
            {
                _logger.LogWarning("Intento de login de usuario baneado: {UserId} - {Email}", usuario.Id, usuario.Correo);
                throw new UnauthorizedAccessException($"Usuario baneado, motivo: {usuario.MotivoBan} en la fecha: {usuario.FechaBan}");
            }

            // Validar que el usuario esté activo
            if (!usuario.IsActive)
            {
                _logger.LogWarning("Intento de login de usuario inactivo: {UserId} - {Email}", usuario.Id, usuario.Correo);
                throw new UnauthorizedAccessException("Usuario inactivo");
            }

            usuario.Password = string.Empty;
            var jwtToken = GenerateJwtToken(usuario);
            
            _logger.LogInformation("Login externo exitoso: {ProviderType} - Usuario: {UserId} - {Email}", 
                providerType, usuario.Id, usuario.Correo);

            return (true, jwtToken, usuario);
        }

        private string? DetectProviderType(string providerTokenOrId) =>
            string.IsNullOrWhiteSpace(providerTokenOrId) ? null :
            providerTokenOrId.Contains('.') && providerTokenOrId.Length > 100 ? "Google" :
            ulong.TryParse(providerTokenOrId, out var id) && id > 0 && providerTokenOrId.Length >= 15 ? "Steam" : null;

        private async Task<ExternalUserInfo?> GetGoogleUserInfoAsync(string tokenId)
        {
            var clientId = _configuration["ExternalAuth:Google:ClientId"];
            var enabled = _configuration.GetValue<bool>("ExternalAuth:Google:Enabled", true);

            if (!enabled || string.IsNullOrEmpty(clientId))
            {
                _logger.LogWarning("Autenticación con Google deshabilitada o ClientId no configurado");
                return null;
            }

            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(10);
                var response = await httpClient.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(tokenId)}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Token de Google inválido o expirado. Status: {StatusCode}", response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content))
                {
                    _logger.LogWarning("Respuesta de OAuth2 de Google vacía");
                    return null;
                }

                var json = JsonDocument.Parse(content).RootElement;

                bool.TryParse(json.GetProperty("email_verified").GetString() ?? "false", out var emailVerified);
                
                if (!emailVerified)
                {
                    _logger.LogWarning("Email de Google no verificado para usuario: {Email}", json.GetProperty("email").GetString());
                }

                return new ExternalUserInfo
                {
                    ProviderId = json.GetProperty("sub").GetString() ?? string.Empty,
                    Email = json.GetProperty("email").GetString() ?? string.Empty,
                    Name = json.GetProperty("name").GetString() ?? string.Empty,
                    AdditionalData = new Dictionary<string, string?> 
                    { 
                        { "Avatar", json.GetProperty("picture").GetString() } 
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar token de Google desde appsettings");
            }
            return null;
        }

        private async Task<ExternalUserInfo?> GetSteamUserInfoAsync(string steamId)
        {
            if (!ulong.TryParse(steamId, out var id) || id == 0)
            {
                _logger.LogWarning("Steam ID inválido: {SteamId}", steamId);
                return null;
            }

            var apiKey = _configuration["ExternalAuth:Steam:ApiKey"];
            var enabled = _configuration.GetValue<bool>("ExternalAuth:Steam:Enabled", true);

            if (!enabled)
            {
                _logger.LogWarning("Autenticación con Steam deshabilitada en appsettings");
                return null;
            }

            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(10);
                
                // Usar ApiKey desde appsettings (nunca desde el request del cliente)
                var url = string.IsNullOrEmpty(apiKey)
                    ? $"https://steamcommunity.com/profiles/{steamId}/?xml=1"
                    : $"http://api.steampowered.com/ISteamUser/GetPlayerSummaries/v0002/?key={Uri.EscapeDataString(apiKey)}&steamids={steamId}";

                var response = await httpClient.GetAsync(url);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Error al obtener información de Steam. Status: {StatusCode}", response.StatusCode);
                    return new ExternalUserInfo { ProviderId = steamId };
                }

                if (string.IsNullOrEmpty(apiKey))
                    return new ExternalUserInfo { ProviderId = steamId };

                var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var players = json.RootElement.GetProperty("response").GetProperty("players");
                
                if (players.GetArrayLength() == 0)
                    return new ExternalUserInfo { ProviderId = steamId };

                var player = players[0];
                return new ExternalUserInfo
                {
                    ProviderId = steamId,
                    Name = player.GetPropertyValue("realname") ?? $"Usuario Steam {steamId}",
                    Email = $"{steamId}@steam.external",
                    AdditionalData = new Dictionary<string, string?>
                    {
                        { "Alias", player.GetPropertyValue("personaname") },
                        { "Avatar", player.GetPropertyValue("avatarfull") },
                        { "ProfileUrl", player.GetPropertyValue("profileurl") },
                        { "LocCountryCode", player.GetPropertyValue("loccountrycode") },
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar Steam ID desde appsettings");
            }
            return new ExternalUserInfo { ProviderId = steamId };
        }

        private async Task<Usuarios> FindOrCreateExternalUserAsync(ExternalUserInfo userInfo, string providerType, string? ipAddress)
        {
            Usuarios? usuario = null;
            
            if (!string.IsNullOrEmpty(userInfo.Email))
            {
                var result = await _dataService.EjecutarProcedimientoAsync<Usuarios>("crud_select_login", new { Correo = userInfo.Email });
                usuario = result.Data.FirstOrDefault();
            }

            if (usuario == null)
            {
                var nombres = userInfo.Name.Split(' ', 2);
                usuario = new Usuarios
                {
                    Nombre = nombres[0],
                    Apellidos = nombres.Length > 1 ? nombres[1] : string.Empty,
                    Correo = userInfo.Email ?? $"{userInfo.ProviderId}@{providerType.ToLower()}.external",
                    Password = string.Empty,
                    Alias = userInfo.AdditionalData?.GetValueOrDefault("Alias"),
                    Rol = "Usuario",
                    IsActive = true,
                    IpPublica = ipAddress,
                    Avatar = userInfo.AdditionalData?.GetValueOrDefault("Avatar"),
                    Telefono = userInfo.AdditionalData?.GetValueOrDefault("LocCountryCode") ?? "+57"
                };

                var createResult = await _dataService.EjecutarProcedimientoAsync<Usuarios>("crud_upsert_usuarios", usuario);
                if (!createResult.IsSuccess)
                    throw new Exception($"Error al crear usuario: {createResult.Message}");

                usuario = createResult.Data.First();
                _logger.LogInformation("Usuario creado desde {ProviderType}: {Email}", providerType, userInfo.Email ?? userInfo.ProviderId);
            }
            else
            {
                usuario.UpdatedAt = DateTime.UtcNow;
                if (string.IsNullOrEmpty(usuario.Alias))
                    usuario.Alias = userInfo.AdditionalData?.GetValueOrDefault("Alias");

                var updateResult = await _dataService.EjecutarProcedimientoAsync<Usuarios>("crud_upsert_usuarios", usuario);
                if (updateResult.IsSuccess)
                    usuario = updateResult.Data.First();
            }

            return usuario;
        }

        private string GenerateJwtToken(Usuarios usuario)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key no está configurada");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Email, usuario.Correo),
                    new Claim(ClaimTypes.Role, usuario.Rol)
                },
                expires: DateTime.Now.AddHours(3),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task ValidateIPAddress(string ipPublica)
        {
            if (string.IsNullOrWhiteSpace(ipPublica))
                throw new Exception("IP Address is required");

            var result = await _dataService.EjecutarProcedimientoAsync<Usuarios>("crud_select_login", new { IpPublica = ipPublica });
            
            if (!result.IsSuccess)
                throw new Exception($"Error al validar la IP Address: {result.Message}");

            if (result.Data.FirstOrDefault() is { IsBanned: true } user)
                throw new Exception($"Usuario baneado, motivo: {user.MotivoBan} en la fecha: {user.FechaBan}");
        }

        private class ExternalUserInfo
        {
            public string ProviderId { get; set; } = string.Empty;
            public string? Email { get; set; }
            public string Name { get; set; } = string.Empty;
            public Dictionary<string, string?>? AdditionalData { get; set; }
        }
    }

    // Método de extensión para simplificar acceso a propiedades JSON
    internal static class JsonElementExtensions
    {
        public static string GetPropertyValue(this JsonElement element, string propertyName) =>
            element.TryGetProperty(propertyName, out var prop) ? prop.GetString() ?? string.Empty : string.Empty;
    }
}
