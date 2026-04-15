using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class FavoriteService : IFavoriteService
{
    private readonly AppDbContext _db;
    private readonly IDateTimeProvider _dateTime;

    public FavoriteService(AppDbContext db, IDateTimeProvider dateTime)
    {
        _db = db;
        _dateTime = dateTime;
    }

    public async Task<FavoriteDto> CreateAsync(Guid userId, CreateFavoriteRequest request)
    {
        var place = await _db.Places.Include(p => p.City).FirstOrDefaultAsync(p => p.Id == request.PlaceId)
            ?? throw new KeyNotFoundException("Place not found.");

        var exists = await _db.Favorites
            .AnyAsync(f => f.UserId == userId && f.PlaceId == request.PlaceId);

        if (exists)
            throw new InvalidOperationException("This place is already in your favorites.");

        var favorite = new Favorite
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PlaceId = request.PlaceId,
            CreatedAt = _dateTime.UtcNow
        };

        _db.Favorites.Add(favorite);
        await _db.SaveChangesAsync();

        return new FavoriteDto(
            favorite.Id,
            favorite.PlaceId,
            place.Name,
            place.City.Slug,
            favorite.CreatedAt
        );
    }

    public async Task<List<FavoriteDto>> GetByUserAsync(Guid userId)
    {
        return await _db.Favorites
            .Include(f => f.Place).ThenInclude(p => p.City)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.ToDto())
            .ToListAsync();
    }
}
