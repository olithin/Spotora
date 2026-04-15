using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface IStayService
{
    Task<PagedResult<StayDto>> GetAllAsync(StayQueryParams query);
}
