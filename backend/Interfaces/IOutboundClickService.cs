using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface IOutboundClickService
{
    Task<OutboundClickDto> TrackClickAsync(Guid? userId, CreateOutboundClickRequest request);
}
