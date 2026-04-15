using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class StayService : IStayService
{
    private readonly AppDbContext _db;

    public StayService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<StayDto>> GetAllAsync(StayQueryParams query)
    {
        var q = _db.StayInfos
            .Include(s => s.Place).ThenInclude(p => p.City)
            .Where(s => s.Place.IsActive);

        if (!string.IsNullOrWhiteSpace(query.CitySlug))
            q = q.Where(s => s.Place.City.Slug == query.CitySlug);

        if (!string.IsNullOrWhiteSpace(query.StayType)
            && Enum.TryParse<StayType>(query.StayType, ignoreCase: true, out var stayType))
        {
            q = q.Where(s => s.StayType == stayType);
        }

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderBy(s => s.PriceFrom)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(s => s.ToDto(s.Place))
            .ToListAsync();

        return new PagedResult<StayDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }
}
