using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DynamicController : BaseApiController
    {
        private readonly IDynamicService _dynamicService;
        private readonly DynamicFilterService _filterService;

        public DynamicController(IDynamicService dynamicService, DynamicFilterService filterService)
        {
            _dynamicService = dynamicService;
            _filterService = filterService;
        }

        [HttpPost("getDinamyc")]
        public async Task<IActionResult> getDinamyc([FromBody] DynamicRequestDto request)
        {
            try
            {
                var modelParameters = request.Operation switch
                {
                    "select" => ProcessSelectOperation(request.Parameters),
                    "upsert" => request.Data,
                    "delete" => request.Data,
                    _ => null
                };

                var result = await _dynamicService.ExecuteMethodDynamicAsync<dynamic>(request.EntityType, request.Operation, modelParameters);

                return OkResponse(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequestResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error interno: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Procesa la operación select con múltiples pasos
        /// </summary>
        private object ProcessSelectOperation(object? Parameters)
        {
            var cleanParameters = _filterService.ValidateAndCleanParameters(Parameters);
            
            return _filterService.ConvertToDictionary(cleanParameters);
        }
    }
}
