using FluentValidation;
using LocalFlow.Api.DTOs;

namespace LocalFlow.Api.Validators;

public class CreateOutboundClickRequestValidator : AbstractValidator<CreateOutboundClickRequest>
{
    public CreateOutboundClickRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.ClickType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TargetUrl).NotEmpty().MaximumLength(500);
    }
}
