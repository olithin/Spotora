using System.Security.Claims;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/listing-suggestions")]
public class ListingSuggestionsController : ControllerBase
{
    private readonly ICommunityService _communityService;

    public ListingSuggestionsController(ICommunityService communityService)
    {
        _communityService = communityService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ListingSuggestionDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateListingSuggestionRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) is { } id ? Guid.Parse(id) : (Guid?)null;
        var result = await _communityService.CreateSuggestionAsync(userId, request);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ListingSuggestionDto>.Ok(result));
    }
}
