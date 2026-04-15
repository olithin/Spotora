namespace LocalFlow.Api.DTOs;

public record CreateReviewRequest(Guid PlaceId, int Rating, string? Comment);

public record ReviewDto(
    Guid Id,
    Guid PlaceId,
    string UserEmail,
    int Rating,
    string? Comment,
    DateTime CreatedAt
);
