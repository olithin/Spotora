using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/places")]
public class PlacesController : ControllerBase
{
    private readonly IPlaceService _placeService;

    public PlacesController(IPlaceService placeService)
    {
        _placeService = placeService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PlaceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PlaceQueryParams query)
    {
        var result = await _placeService.GetAllAsync(query);
        return Ok(ApiResponse<PagedResult<PlaceDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PlaceDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var place = await _placeService.GetByIdAsync(id);
        if (place is null)
            return NotFound(ApiResponse.Fail("Place not found."));

        return Ok(ApiResponse<PlaceDetailDto>.Ok(place));
    }
}
