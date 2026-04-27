using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Interface;
using ApiRestWorldGaming.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : BaseApiController
    {
        /// <summary>
        /// Servicio de autenticación
        /// </summary>
        private readonly IAuth _authService;
        /// <summary>
        /// Constructor de la clase AuthController
        /// </summary>
        /// <param name="authService">Servicio de autenticación</param>
        /// <param name="mapper">AutoMapper</param>
        public AuthController(IAuth authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Inicio de sesión
        /// </summary>
        /// <param name="request">Credenciales de inicio de sesión</param>
        /// <returns>Token de autenticación</returns>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var ipAddress = HttpContext.Items["IpAddress"] as string;

            var (success, token, user) = await _authService.LoginAsync(request);
            if (!success)
                return UnauthorizedResponse("Credenciales inválidas");

            return OkResponse(new { token, user }, "Inicio de sesión exitoso");
        }


        /// <summary>
        /// Registro de usuario
        /// </summary>
        /// <param name="usuario">Usuario a registrar</param>
        /// <returns>Mensaje de éxito o error</returns>
        [AllowAnonymous]
        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] Usuarios usuario)
        {
            var ipAddress = HttpContext.Items["IpAddress"] as string;
            usuario.IpPublica = ipAddress;

            var resultado = await _authService.RegistrarAsync(usuario);
            if (!resultado)
                return BadRequestResponse("Error al registrar usuario");

            return OkResponse("Usuario registrado exitosamente");
        }

        /// <summary>
        /// Cambio de contraseña
        /// </summary>
        /// <param name="request">Usuario a cambiar la contraseña</param>
        /// <returns>Mensaje de éxito o error</returns>
        [HttpPost("ChangePassword")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] CambioPasswordRequest request)
        {
            var claimValue = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                ?? throw new UnauthorizedAccessException("Usuario no autenticado");
            var usuarioId = int.Parse(claimValue);
            var resultado = await _authService.CambiarPasswordAsync(usuarioId, request.PasswordActual, request.PasswordNuevo);

            if (!resultado)
                return BadRequestResponse("Error al cambiar la contraseña");

            return OkResponse("Contraseña actualizada exitosamente");
        }

        /// <summary>
        /// Recuperación de contraseña
        /// </summary>
        /// <param name="request">Usuario a recuperar la contraseña</param>
        /// <returns>Mensaje de éxito o error</returns>
        [AllowAnonymous]
        [HttpPost("recuperar-password")]
        public async Task<IActionResult> RecuperarPassword([FromBody] string Correo)
        {
            var resultado = await _authService.RecuperarPasswordAsync(Correo);
            if (!resultado)
                return BadRequestResponse("Error al procesar la solicitud");

            return OkResponse("Se ha enviado un correo con instrucciones");
        }

        /// <summary>
        /// Inicio de sesión genérico con proveedores externos (Google, Steam, etc.)
        /// El sistema detecta automáticamente el tipo de proveedor basado en el formato del token/ID
        /// </summary>
        /// <param name="request">Token o ID del proveedor externo</param>
        /// <returns>Token de autenticación JWT</returns>
        /// <summary>
        /// Inicio de sesión genérico con proveedores externos (Google, Steam, etc.)
        /// El sistema detecta automáticamente el tipo de proveedor basado en el formato del token/ID
        /// </summary>
        /// <param name="request">Token o ID del proveedor externo</param>
        /// <returns>Token de autenticación JWT</returns>
        [AllowAnonymous]
        [HttpPost("login/external")]
        public async Task<IActionResult> LoginExternal([FromBody] ExternalLoginRequestDto request)
        {
            try
            {
                var ipAddress = HttpContext.Items["IpAddress"] as string;

                var (success, token, user) = await _authService.LoginExternalAsync(
                    request.ProviderTokenOrId, 
                    request.ProviderType, 
                    ipAddress);
                
                if (!success)
                    return UnauthorizedResponse("Token o ID inválido o no se pudo autenticar");

                return OkResponse(new { token, user }, "Inicio de sesión externo exitoso");
            }
            catch (UnauthorizedAccessException ex)
            {
                return UnauthorizedResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequestResponse(ex.Message);
            }
        }
    }
}
