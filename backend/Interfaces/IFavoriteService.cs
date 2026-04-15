using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface IFavoriteService
{
    Task<FavoriteDto> CreateAsync(Guid userId, CreateFavoriteRequest request);
    Task<List<FavoriteDto>> GetByUserAsync(Guid userId);
}
