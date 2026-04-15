using FluentValidation;
using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Validators;

public class CreateLeadRequestValidator : AbstractValidator<CreateLeadRequest>
{
    public CreateLeadRequestValidator()
    {
        RuleFor(x => x.LocalProductListingId).NotEmpty();
        RuleFor(x => x.ContactMethod).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

public class CreateContactRevealRequestValidator : AbstractValidator<CreateContactRevealRequest>
{
    public CreateContactRevealRequestValidator()
    {
        RuleFor(x => x.LocalProductListingId).NotEmpty();
        RuleFor(x => x.RevealType).NotEmpty().MaximumLength(50);
    }
}

public class CreateReservationRequestDtoValidator : AbstractValidator<CreateReservationRequestDto>
{
    public CreateReservationRequestDtoValidator()
    {
        RuleFor(x => x.LocalProductListingId).NotEmpty();
        RuleFor(x => x.RequestedQuantity).GreaterThan(0).When(x => x.RequestedQuantity.HasValue);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}
