using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/local-products")]
public class LocalProductsController : ControllerBase
{
    private readonly ILocalProductService _localProductService;

    public LocalProductsController(ILocalProductService localProductService)
    {
        _localProductService = localProductService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<LocalProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] LocalProductQueryParams query)
    {
        var result = await _localProductService.GetAllAsync(query);
        return Ok(ApiResponse<PagedResult<LocalProductDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<LocalProductDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _localProductService.GetByIdAsync(id);
        if (product is null)
            return NotFound(ApiResponse.Fail("Local product listing not found."));

        return Ok(ApiResponse<LocalProductDetailDto>.Ok(product));
    }
}
