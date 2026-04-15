using System.Security.Claims;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/contact-reveals")]
public class ContactRevealsController : ControllerBase
{
    private readonly ILeadService _leadService;

    public ContactRevealsController(ILeadService leadService)
    {
        _leadService = leadService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ContactRevealDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateContactRevealRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) is { } id ? Guid.Parse(id) : (Guid?)null;
        var result = await _leadService.CreateContactRevealAsync(userId, request);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ContactRevealDto>.Ok(result));
    }
}
