using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Route("api/affiliate-offers")]
public class AffiliateOffersController : ControllerBase
{
    private readonly IAffiliateService _affiliateService;

    public AffiliateOffersController(IAffiliateService affiliateService)
    {
        _affiliateService = affiliateService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AffiliateOfferDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] AffiliateQueryParams query)
    {
        var result = await _affiliateService.GetOffersAsync(query);
        return Ok(ApiResponse<PagedResult<AffiliateOfferDto>>.Ok(result));
    }
}
