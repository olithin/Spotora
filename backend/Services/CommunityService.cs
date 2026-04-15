using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class CommunityService : ICommunityService
{
    private readonly AppDbContext _db;
    private readonly IDateTimeProvider _dateTime;

    public CommunityService(AppDbContext db, IDateTimeProvider dateTime)
    {
        _db = db;
        _dateTime = dateTime;
    }

    public async Task<ListingSuggestionDto> CreateSuggestionAsync(Guid? userId, CreateListingSuggestionRequest request)
    {
        var cityExists = await _db.Cities.AnyAsync(c => c.Id == request.CityId && c.IsActive);
        if (!cityExists)
            throw new KeyNotFoundException("City not found.");

        var suggestion = new ListingSuggestion
        {
            Id = Guid.NewGuid(),
            CityId = request.CityId,
            SubmittedByUserId = userId,
            SellerName = request.SellerName,
            ProductType = request.ProductType,
            ContactInfo = request.ContactInfo,
            Notes = request.Notes,
            Status = SuggestionStatus.New,
            CreatedAt = _dateTime.UtcNow
        };

        _db.ListingSuggestions.Add(suggestion);
        await _db.SaveChangesAsync();

        return new ListingSuggestionDto(suggestion.Id, suggestion.Status.ToString(), suggestion.CreatedAt);
    }

    public async Task<ListingReportDto> CreateReportAsync(Guid? userId, CreateListingReportRequest request)
    {
        var listingExists = await _db.LocalProductListings.AnyAsync(l => l.Id == request.LocalProductListingId);
        if (!listingExists)
            throw new KeyNotFoundException("Listing not found.");

        var report = new ListingReport
        {
            Id = Guid.NewGuid(),
            LocalProductListingId = request.LocalProductListingId,
            UserId = userId,
            Reason = request.Reason,
            CreatedAt = _dateTime.UtcNow
        };

        _db.ListingReports.Add(report);
        await _db.SaveChangesAsync();

        return new ListingReportDto(report.Id, report.CreatedAt);
    }
}
