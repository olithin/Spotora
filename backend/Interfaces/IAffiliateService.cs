using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface IAffiliateService
{
    Task<PagedResult<AffiliateOfferDto>> GetOffersAsync(AffiliateQueryParams query);
}
