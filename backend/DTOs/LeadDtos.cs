namespace LocalFlow.Api.DTOs;

public record CreateLeadRequest(
    Guid LocalProductListingId,
    string ContactMethod,
    string? Notes
);

public record LeadRequestDto(Guid Id, string Status, DateTime CreatedAt);

public record CreateContactRevealRequest(
    Guid LocalProductListingId,
    string RevealType
);

public record ContactRevealDto(Guid Id, string Status, DateTime CreatedAt);

public record CreateReservationRequestDto(
    Guid LocalProductListingId,
    DateTime? RequestedDate,
    int? RequestedQuantity,
    string? Notes
);

public record ReservationRequestDto(Guid Id, string Status, DateTime CreatedAt);
