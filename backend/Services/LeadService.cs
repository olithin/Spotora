using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Services;

public class LeadService : ILeadService
{
    private readonly AppDbContext _db;
    private readonly IDateTimeProvider _dateTime;

    public LeadService(AppDbContext db, IDateTimeProvider dateTime)
    {
        _db = db;
        _dateTime = dateTime;
    }

    public async Task<LeadRequestDto> CreateLeadAsync(Guid? userId, CreateLeadRequest request)
    {
        var listingExists = await _db.LocalProductListings.AnyAsync(l => l.Id == request.LocalProductListingId && l.IsActive);
        if (!listingExists)
            throw new KeyNotFoundException("Listing not found.");

        var lead = new LeadRequest
        {
            Id = Guid.NewGuid(),
            LocalProductListingId = request.LocalProductListingId,
            UserId = userId,
            ContactMethod = request.ContactMethod,
            Notes = request.Notes,
            Status = LeadStatus.New,
            CreatedAt = _dateTime.UtcNow
        };

        _db.LeadRequests.Add(lead);
        await _db.SaveChangesAsync();

        return new LeadRequestDto(lead.Id, lead.Status.ToString(), lead.CreatedAt);
    }

    public async Task<ContactRevealDto> CreateContactRevealAsync(Guid? userId, CreateContactRevealRequest request)
    {
        var listingExists = await _db.LocalProductListings.AnyAsync(l => l.Id == request.LocalProductListingId && l.IsActive);
        if (!listingExists)
            throw new KeyNotFoundException("Listing not found.");

        var reveal = new ContactReveal
        {
            Id = Guid.NewGuid(),
            LocalProductListingId = request.LocalProductListingId,
            UserId = userId,
            RevealType = request.RevealType,
            Status = ContactRevealStatus.Revealed,
            CreatedAt = _dateTime.UtcNow
        };

        _db.ContactReveals.Add(reveal);
        await _db.SaveChangesAsync();

        return new ContactRevealDto(reveal.Id, reveal.Status.ToString(), reveal.CreatedAt);
    }

    public async Task<ReservationRequestDto> CreateReservationAsync(Guid? userId, CreateReservationRequestDto request)
    {
        var listingExists = await _db.LocalProductListings.AnyAsync(l => l.Id == request.LocalProductListingId && l.IsActive);
        if (!listingExists)
            throw new KeyNotFoundException("Listing not found.");

        var reservation = new ReservationRequest
        {
            Id = Guid.NewGuid(),
            LocalProductListingId = request.LocalProductListingId,
            UserId = userId,
            RequestedDate = request.RequestedDate,
            RequestedQuantity = request.RequestedQuantity,
            Notes = request.Notes,
            Status = ReservationStatus.Pending,
            CreatedAt = _dateTime.UtcNow
        };

        _db.ReservationRequests.Add(reservation);
        await _db.SaveChangesAsync();

        return new ReservationRequestDto(reservation.Id, reservation.Status.ToString(), reservation.CreatedAt);
    }
}
