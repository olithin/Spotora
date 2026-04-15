using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/stays")]
public class StaysController : ControllerBase
{
    private readonly IStayService _stayService;

    public StaysController(IStayService stayService)
    {
        _stayService = stayService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StayDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] StayQueryParams query)
    {
        var result = await _stayService.GetAllAsync(query);
        return Ok(ApiResponse<PagedResult<StayDto>>.Ok(result));
    }
}
