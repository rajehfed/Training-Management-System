using FluentValidation;

namespace TMS.Application.Commercial.OfferApp.Commands.UpdateOffer;

public class UpdateOfferCommandValidator : AbstractValidator<UpdateOfferCommand>
{
    public UpdateOfferCommandValidator()
    {
        RuleFor(x => x.OfferId)
            .GreaterThan(0).WithMessage("OfferId must be greater than 0.");
        RuleFor(x => x.SellableItemId)
            .GreaterThan(0).WithMessage("SellableItemId must be greater than 0.");
        RuleFor(x => x.ProductPrice)
            .GreaterThan(0).WithMessage("ProductPrice must be greater than 0.");
    }
}
