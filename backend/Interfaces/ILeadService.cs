using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Interfaces;

public interface ILeadService
{
    Task<LeadRequestDto> CreateLeadAsync(Guid? userId, CreateLeadRequest request);
    Task<ContactRevealDto> CreateContactRevealAsync(Guid? userId, CreateContactRevealRequest request);
    Task<ReservationRequestDto> CreateReservationAsync(Guid? userId, CreateReservationRequestDto request);
}
