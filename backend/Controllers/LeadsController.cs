using System.Security.Claims;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/leads")]
public class LeadsController : ControllerBase
{
    private readonly ILeadService _leadService;

    public LeadsController(ILeadService leadService)
    {
        _leadService = leadService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LeadRequestDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateLeadRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) is { } id ? Guid.Parse(id) : (Guid?)null;
        var result = await _leadService.CreateLeadAsync(userId, request);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<LeadRequestDto>.Ok(result));
    }
}
