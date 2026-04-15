using Qa.TestFramework.Models;

namespace Qa.TestFramework.Builders;

public sealed class FavoriteRequestBuilder
{
    private Guid _placeId;

    public FavoriteRequestBuilder ForPlace(Guid placeId)
    {
        _placeId = placeId;
        return this;
    }

    public CreateFavoriteRequestDto Build() => new() { PlaceId = _placeId };
}
