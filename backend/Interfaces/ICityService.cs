using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface ICityService
{
    Task<List<CityDto>> GetAllAsync();
    Task<CityDetailDto?> GetBySlugAsync(string slug);
}
