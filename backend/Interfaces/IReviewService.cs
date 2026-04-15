using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> CreateAsync(Guid userId, CreateReviewRequest request);
}
