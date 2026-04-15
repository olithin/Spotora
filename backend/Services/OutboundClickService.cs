using LocalFlow.Api.Data;
using LocalFlow.Api.DTOs;
using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;

namespace LocalFlow.Api.Services;

public class OutboundClickService : IOutboundClickService
{
    private readonly AppDbContext _db;
    private readonly IDateTimeProvider _dateTime;

    public OutboundClickService(AppDbContext db, IDateTimeProvider dateTime)
    {
        _db = db;
        _dateTime = dateTime;
    }

    public async Task<OutboundClickDto> TrackClickAsync(Guid? userId, CreateOutboundClickRequest request)
    {
        if (!Enum.TryParse<ClickType>(request.ClickType, ignoreCase: true, out var clickType))
            throw new ArgumentException($"Invalid click type: {request.ClickType}");

        var click = new OutboundClick
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CityId = request.CityId,
            PlaceId = request.PlaceId,
            LocalProductListingId = request.LocalProductListingId,
            AffiliateOfferId = request.AffiliateOfferId,
            ClickType = clickType,
            TargetUrl = request.TargetUrl,
            CreatedAt = _dateTime.UtcNow
        };

        _db.OutboundClicks.Add(click);
        await _db.SaveChangesAsync();

        return new OutboundClickDto(click.Id, click.CreatedAt);
    }
}
