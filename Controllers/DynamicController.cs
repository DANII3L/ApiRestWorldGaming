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

        public DynamicController(IDynamicService dynamicService)
        {
            _dynamicService = dynamicService;
        }

        [HttpPost("getDinamyc")]
        public async Task<IActionResult> getDinamyc([FromBody] DynamicRequestDto request)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<dynamic>(request);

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
    }
}
