using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace ApiRestWorldGaming.Security
{
    /// <summary>
    /// Middleware para manejar errores de autenticación JWT y devolver mensajes personalizados
    /// </summary>
    public class JwtErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (SecurityTokenExpiredException)
            {
                await HandleJwtError(context, "Token expirado", 401);
            }
            catch (SecurityTokenInvalidSignatureException)
            {
                await HandleJwtError(context, "Token inválido: firma incorrecta", 401);
            }
            catch (SecurityTokenInvalidIssuerException)
            {
                await HandleJwtError(context, "Token inválido: emisor incorrecto", 401);
            }
            catch (SecurityTokenInvalidAudienceException)
            {
                await HandleJwtError(context, "Token inválido: audiencia incorrecta", 401);
            }
            catch (SecurityTokenException)
            {
                await HandleJwtError(context, "Token inválido", 401);
            }
        }

        private async Task HandleJwtError(HttpContext context, string message, int statusCode)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var errorResponse = new
            {
                success = false,
                message = message,
                statusCode = statusCode
            };

            var jsonResponse = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(jsonResponse);
        }
    }
} 
