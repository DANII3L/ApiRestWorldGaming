using System.Text;
using ApiRestWorldGaming.Models;
using System.Security.Claims;
using ApiRestWorldGaming.Interface;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using ApiRestWorldGaming.Services.Interface;
using AutoMapper;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services
{
    public class AuthService : IAuth
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IDataService _dataService;
        private readonly IPasswordArgon2 _passwordArgon2;

        public AuthService(
            IConfiguration configuration,
            IDataService dataService,
            IMapper mapper,
            IPasswordArgon2 passwordArgon2)
        {
            _configuration = configuration;
            _dataService = dataService;
            _mapper = mapper;
            _passwordArgon2 = passwordArgon2;
        }

        public async Task<(bool success, string? token, Usuarios? user)> LoginAsync(LoginRequestDto loginRequestDto)
        {
            var result = await _dataService.EjecutarProcedimientoAsync<Usuarios>(
                "crud_select_login",
                loginRequestDto
            );

            var authResponse = result.Data.FirstOrDefault();

            if (authResponse == null || !_passwordArgon2.VerifyArgon2(loginRequestDto.Password, authResponse.Password))
                return (false, null, null);

            var token = GenerateJwtToken(authResponse);

            authResponse.Password = "";

            return (true, token, authResponse);
        }

        public async Task<bool> RegistrarAsync(Usuarios usuario)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<Usuarios>(
                    "crud_insert_usuario",
                    usuario
                );  

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> CambiarPasswordAsync(int entidadId, string passwordActual, string passwordNuevo)
        {
            //var usuario = await _usuarioService.GetByIdAsync(entidadId);
            //if (usuario == null || !_passwordArgon2.VerifyArgon2(passwordActual, usuario.Password))
                return false;

           // usuario.Password = _passwordArgon2.Argon2(passwordNuevo);
            //await _usuarioService.UpdateAsync(entidadId, usuario);

            //await _auditoriaService.RegistrarAccionAsync(entidadId, "CambioPassword", "Contraseña actualizada");

            //return true;
        }

        public async Task<bool> RecuperarPasswordAsync(string correo)
        {
           // var usuario = await _usuarioService.GetByEmailAsync(correo);
            //if (usuario == null)
              //  return false;

           // var tempPassword = GenerateTempPassword();
            //usuario.Password = _passwordArgon2.Argon2(tempPassword);
           // await _usuarioService.UpdateAsync(usuario.EntidadId, usuario);

           // await _auditoriaService.RegistrarAccionAsync(usuario.EntidadId, "RecuperacionPassword", "Solicitud de recuperación de contraseña");

            return true;
        }

        private string GenerateJwtToken(Usuarios authResponseDto)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key no está configurada");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, authResponseDto.Id.ToString()),
                new Claim(ClaimTypes.Email, authResponseDto.Correo),
                new Claim(ClaimTypes.Role, authResponseDto.Rol.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
