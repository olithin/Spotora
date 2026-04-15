using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/cities")]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;

    public CitiesController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<CityDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var cities = await _cityService.GetAllAsync();
        return Ok(ApiResponse<List<CityDto>>.Ok(cities));
    }

    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(ApiResponse<CityDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var city = await _cityService.GetBySlugAsync(slug);
        if (city is null)
            return NotFound(ApiResponse.Fail("City not found."));

        return Ok(ApiResponse<CityDetailDto>.Ok(city));
    }
}
