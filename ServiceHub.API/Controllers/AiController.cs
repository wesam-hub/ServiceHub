using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceHub.Application.DTOS;
using ServiceHub.Application.Interfaces;
using ServiceHub.Application.Interfaces.Ai;

namespace ServiceHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiController : ControllerBase
    {
        private readonly IAiService _aiService;

        public AiController(IAiService aiService)
        {
            _aiService = aiService;
        }

        [Authorize(Roles = "Employee")]
        [HttpPost("analyze-request")]
        public async Task<IActionResult> AnalyzeRequest(
            AnalyzeRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest("Title is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                return BadRequest("Description is required.");
            }

            var result =
                await _aiService.AnalyzeRequestAsync(
                    dto.Title,
                    dto.Description);

            return Ok(result);
        }
    }
}