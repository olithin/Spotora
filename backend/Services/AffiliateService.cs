using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class AffiliateService : IAffiliateService
{
    private readonly AppDbContext _db;

    public AffiliateService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<AffiliateOfferDto>> GetOffersAsync(AffiliateQueryParams query)
    {
        var q = _db.AffiliateOffers.Where(a => a.IsActive);

        if (!string.IsNullOrWhiteSpace(query.CitySlug))
            q = q.Where(a => a.City.Slug == query.CitySlug);

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderByDescending(a => a.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(a => new AffiliateOfferDto(
                a.Id, a.Title, a.PartnerName, a.ExternalUrl, a.Category, a.CommissionModel))
            .ToListAsync();

        return new PagedResult<AffiliateOfferDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }
}
