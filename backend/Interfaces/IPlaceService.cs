using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface IPlaceService
{
    Task<PagedResult<PlaceDto>> GetAllAsync(PlaceQueryParams query);
    Task<PlaceDetailDto?> GetByIdAsync(Guid id);
}
