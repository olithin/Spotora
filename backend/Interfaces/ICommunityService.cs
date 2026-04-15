using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface ICommunityService
{
    Task<ListingSuggestionDto> CreateSuggestionAsync(Guid? userId, CreateListingSuggestionRequest request);
    Task<ListingReportDto> CreateReportAsync(Guid? userId, CreateListingReportRequest request);
}
