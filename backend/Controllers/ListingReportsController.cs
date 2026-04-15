using System.Security.Claims;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/listing-reports")]
public class ListingReportsController : ControllerBase
{
    private readonly ICommunityService _communityService;

    public ListingReportsController(ICommunityService communityService)
    {
        _communityService = communityService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ListingReportDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateListingReportRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) is { } id ? Guid.Parse(id) : (Guid?)null;
        var result = await _communityService.CreateReportAsync(userId, request);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ListingReportDto>.Ok(result));
    }
}
