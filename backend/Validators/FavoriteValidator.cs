using FluentValidation;
using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Validators;

public class CreateFavoriteRequestValidator : AbstractValidator<CreateFavoriteRequest>
{
    public CreateFavoriteRequestValidator()
    {
        RuleFor(x => x.PlaceId).NotEmpty().WithMessage("PlaceId is required.");
    }
}
