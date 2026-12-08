using FluentValidation;

namespace TMS.Application.Commercial.OfferApp.Commands.ChangeSellableItem;

public class ChangeSellableItemCommandValidator : AbstractValidator<ChangeSellableItemCommand>
{
    public ChangeSellableItemCommandValidator()
    {
        RuleFor((x) => x.OfferId)
            .GreaterThan(0).WithMessage("OfferId must be greater than 0.");
        RuleFor((x) => x.NewSellableItemId)
            .GreaterThan(0).WithMessage("NewSellableItemId must be greater than 0.");
    }
}
