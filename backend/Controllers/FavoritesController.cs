using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalFlow.Api.Controllers;

[ApiController]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;
    private readonly ICurrentUserService _currentUser;

    public FavoritesController(IFavoriteService favoriteService, ICurrentUserService currentUser)
    {
        _favoriteService = favoriteService;
        _currentUser = currentUser;
    }

    [HttpPost("api/favorites")]
    [ProducesResponseType(typeof(ApiResponse<FavoriteDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateFavoriteRequest request)
    {
        var favorite = await _favoriteService.CreateAsync(_currentUser.UserId, request);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<FavoriteDto>.Ok(favorite, "Added to favorites."));
    }

    [HttpGet("api/me/favorites")]
    [ProducesResponseType(typeof(ApiResponse<List<FavoriteDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyFavorites()
    {
        var favorites = await _favoriteService.GetByUserAsync(_currentUser.UserId);
        return Ok(ApiResponse<List<FavoriteDto>>.Ok(favorites));
    }
}
