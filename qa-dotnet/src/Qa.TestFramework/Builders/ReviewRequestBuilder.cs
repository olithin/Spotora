using Qa.TestFramework.Models;

namespace Qa.TestFramework.Builders;

public sealed class ReviewRequestBuilder
{
    private Guid _placeId;
    private int _rating = 5;
    private string? _comment = "QA automated review";

    public ReviewRequestBuilder ForPlace(Guid placeId)
    {
        _placeId = placeId;
        return this;
    }

    public ReviewRequestBuilder WithRating(int rating)
    {
        _rating = rating;
        return this;
    }

    public ReviewRequestBuilder WithComment(string? comment)
    {
        _comment = comment;
        return this;
    }

    public CreateReviewRequestDto Build() => new()
    {
        PlaceId = _placeId,
        Rating = _rating,
        Comment = _comment,
    };
}
