using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using LocalFlow.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;
    private readonly IDateTimeProvider _dateTime;

    public ReviewService(AppDbContext db, IDateTimeProvider dateTime)
    {
        _db = db;
        _dateTime = dateTime;
    }

    public async Task<ReviewDto> CreateAsync(Guid userId, CreateReviewRequest request)
    {
        var place = await _db.Places.FindAsync(request.PlaceId)
            ?? throw new KeyNotFoundException("Place not found.");

        var alreadyReviewed = await _db.Reviews
            .AnyAsync(r => r.PlaceId == request.PlaceId && r.UserId == userId);

        if (alreadyReviewed)
            throw new InvalidOperationException("You have already reviewed this place.");

        var review = new Review
        {
            Id = Guid.NewGuid(),
            PlaceId = request.PlaceId,
            UserId = userId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = _dateTime.UtcNow
        };

        _db.Reviews.Add(review);

        // Recalculate average rating for the place
        var ratings = await _db.Reviews
            .Where(r => r.PlaceId == request.PlaceId)
            .Select(r => r.Rating)
            .ToListAsync();

        ratings.Add(review.Rating);
        place.AverageRating = Math.Round(ratings.Average(), 2);

        await _db.SaveChangesAsync();

        var saved = await _db.Reviews
            .Include(r => r.User)
            .FirstAsync(r => r.Id == review.Id);

        return saved.ToDto();
    }
}
