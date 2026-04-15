using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface ILocalProductService
{
    Task<PagedResult<LocalProductDto>> GetAllAsync(LocalProductQueryParams query);
    Task<LocalProductDetailDto?> GetByIdAsync(Guid id);
}
