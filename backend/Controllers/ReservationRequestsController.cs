using System.Security.Claims;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/reservation-requests")]
public class ReservationRequestsController : ControllerBase
{
    private readonly ILeadService _leadService;

    public ReservationRequestsController(ILeadService leadService)
    {
        _leadService = leadService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ReservationRequestDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateReservationRequestDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) is { } id ? Guid.Parse(id) : (Guid?)null;
        var result = await _leadService.CreateReservationAsync(userId, request);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ReservationRequestDto>.Ok(result));
    }
}
