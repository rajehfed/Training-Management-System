using FluentValidation;

namespace TMS.Application.Commercial.OfferApp.Commands.ChangePrice;

public class ChangePriceCommandValidator : AbstractValidator<ChangePriceCommand>
{
    public ChangePriceCommandValidator()
    {
        RuleFor((x) => x.OfferId)
            .GreaterThan(0).WithMessage("OfferId must be greater than 0.");
        RuleFor((x) => x.NewPrice)
            .GreaterThan(0).WithMessage("NewPrice must be greater than 0.");
    }
}
