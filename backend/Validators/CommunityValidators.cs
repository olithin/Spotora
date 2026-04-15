using FluentValidation;
using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Validators;

public class CreateListingSuggestionRequestValidator : AbstractValidator<CreateListingSuggestionRequest>
{
    public CreateListingSuggestionRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.SellerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ProductType).MaximumLength(100);
        RuleFor(x => x.ContactInfo).MaximumLength(200);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

public class CreateListingReportRequestValidator : AbstractValidator<CreateListingReportRequest>
{
    public CreateListingReportRequestValidator()
    {
        RuleFor(x => x.LocalProductListingId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}
