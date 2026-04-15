using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class LocalProductService : ILocalProductService
{
    private readonly AppDbContext _db;

    public LocalProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<LocalProductDto>> GetAllAsync(LocalProductQueryParams query)
    {
        var q = _db.LocalProductListings
            .Include(l => l.ProductCategory)
            .Include(l => l.City)
            .Include(l => l.Photos)
            .Where(l => l.IsActive);

        if (!string.IsNullOrWhiteSpace(query.CitySlug))
            q = q.Where(l => l.City.Slug == query.CitySlug);

        if (!string.IsNullOrWhiteSpace(query.ProductCategorySlug))
            q = q.Where(l => l.ProductCategory.Slug == query.ProductCategorySlug);

        if (query.IsVerified.HasValue)
            q = q.Where(l => l.IsVerified == query.IsVerified.Value);

        if (!string.IsNullOrWhiteSpace(query.SellerType)
            && Enum.TryParse<SellerType>(query.SellerType, ignoreCase: true, out var sellerType))
        {
            q = q.Where(l => l.SellerType == sellerType);
        }

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderByDescending(l => l.IsVerified)
            .ThenByDescending(l => l.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(l => l.ToDto())
            .ToListAsync();

        return new PagedResult<LocalProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<LocalProductDetailDto?> GetByIdAsync(Guid id)
    {
        var listing = await _db.LocalProductListings
            .Include(l => l.City)
            .Include(l => l.ProductCategory)
            .Include(l => l.Photos)
            .FirstOrDefaultAsync(l => l.Id == id && l.IsActive);

        return listing?.ToDetailDto();
    }
}
