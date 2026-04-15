using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class CityService : ICityService
{
    private readonly AppDbContext _db;

    public CityService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<CityDto>> GetAllAsync()
    {
        return await _db.Cities
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => c.ToDto())
            .ToListAsync();
    }

    public async Task<CityDetailDto?> GetBySlugAsync(string slug)
    {
        return await _db.Cities
            .Where(c => c.Slug == slug && c.IsActive)
            .Include(c => c.Places.Where(p => p.IsActive))
            .Include(c => c.LocalProductListings.Where(l => l.IsActive))
            .Select(c => c.ToDetailDto())
            .FirstOrDefaultAsync();
    }
}
