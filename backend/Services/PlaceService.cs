using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class PlaceService : IPlaceService
{
    private readonly AppDbContext _db;
    private readonly IDateTimeProvider _dateTime;

    public PlaceService(AppDbContext db, IDateTimeProvider dateTime)
    {
        _db = db;
        _dateTime = dateTime;
    }

    public async Task<PagedResult<PlaceDto>> GetAllAsync(PlaceQueryParams query)
    {
        var q = _db.Places
            .Include(p => p.PlaceCategories).ThenInclude(pc => pc.Category)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query.CitySlug))
            q = q.Where(p => p.City.Slug == query.CitySlug);

        if (!string.IsNullOrWhiteSpace(query.CategorySlug))
            q = q.Where(p => p.PlaceCategories.Any(pc => pc.Category.Slug == query.CategorySlug));

        if (query.IsFeatured.HasValue)
            q = q.Where(p => p.IsFeatured == query.IsFeatured.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(p => EF.Functions.ILike(p.Name, $"%{query.Search}%"));

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderByDescending(p => p.IsFeatured)
            .ThenBy(p => p.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => p.ToDto())
            .ToListAsync();

        return new PagedResult<PlaceDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<PlaceDetailDto?> GetByIdAsync(Guid id)
    {
        var place = await _db.Places
            .Include(p => p.City)
            .Include(p => p.PlaceCategories).ThenInclude(pc => pc.Category)
            .Include(p => p.StayInfo)
            .Include(p => p.Reviews).ThenInclude(r => r.User)
            .Include(p => p.Promotions)
            .Include(p => p.OpeningHours)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        return place?.ToDetailDto(_dateTime.UtcNow);
    }
}
