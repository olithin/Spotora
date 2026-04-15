using System.Security.Claims;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/outbound-clicks")]
public class OutboundClicksController : ControllerBase
{
    private readonly IOutboundClickService _clickService;

    public OutboundClicksController(IOutboundClickService clickService)
    {
        _clickService = clickService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<OutboundClickDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Track([FromBody] CreateOutboundClickRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) is { } id ? Guid.Parse(id) : (Guid?)null;
        var result = await _clickService.TrackClickAsync(userId, request);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<OutboundClickDto>.Ok(result));
    }
}
