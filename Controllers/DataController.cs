using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly IDataService _dataService;

        public DataController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet("test-connection")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var isValid = await _dataService.ValidarConexionAsync();
                return Ok(new { IsValid = isValid, Message = isValid ? "Conexión exitosa" : "Error de conexión" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpGet("server-info")]
        public async Task<IActionResult> GetServerInfo()
        {
            try
            {
                var serverInfo = await _dataService.ObtenerInformacionServidorAsync();
                return Ok(serverInfo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpPost("execute-procedure")]
        public async Task<IActionResult> ExecuteProcedure([FromBody] ProcedureRequest request)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<object>(request.ProcedureName, request.Parameters);
                
                if (result.IsSuccess)
                {
                    return Ok(new { Success = true, Data = result.Data, Message = result.Message });
                }
                else
                {
                    return BadRequest(new { Success = false, Error = result.Message });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpPost("bulk-insert-users")]
        public async Task<IActionResult> BulkInsertUsers([FromBody] List<Usuario> usuarios)
        {
            try
            {
                var result = await _dataService.InsertarUsuariosMasivamenteAsync(usuarios);
                
                if (result.IsSuccess)
                {
                    return Ok(new { 
                        Success = true, 
                        Message = result.Message,
                        RowsAffected = result.RowsAffected,
                        ExecutionTimeMs = result.ExecutionTimeMs,
                        Stats = result.Stats
                    });
                }
                else
                {
                    return BadRequest(new { Success = false, Error = result.Message });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpPut("bulk-update-users")]
        public async Task<IActionResult> BulkUpdateUsers([FromBody] List<Usuario> usuarios)
        {
            try
            {
                var result = await _dataService.ActualizarUsuariosMasivamenteAsync(usuarios);
                
                if (result.IsSuccess)
                {
                    return Ok(new { 
                        Success = true, 
                        Message = result.Message,
                        RowsAffected = result.RowsAffected,
                        ExecutionTimeMs = result.ExecutionTimeMs,
                        Stats = result.Stats
                    });
                }
                else
                {
                    return BadRequest(new { Success = false, Error = result.Message });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }

    public class ProcedureRequest
    {
        public string ProcedureName { get; set; } = string.Empty;
        public object Parameters { get; set; } = new();
    }
} 
