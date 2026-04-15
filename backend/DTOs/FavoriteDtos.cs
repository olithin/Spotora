namespace LocalFlow.Api.DTOs;

public record CreateFavoriteRequest(Guid PlaceId);

public record FavoriteDto(
    Guid Id,
    Guid PlaceId,
    string PlaceName,
    string CitySlug,
    DateTime CreatedAt
);
