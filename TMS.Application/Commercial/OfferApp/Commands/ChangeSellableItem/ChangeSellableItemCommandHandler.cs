using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Offer;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.ChangeSellableItem;

public class ChangeSellableItemCommandHandler : IRequestHandler<ChangeSellableItemCommand, ResultBase>
{
    private readonly IOfferRepository _offerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeSellableItemCommandHandler(IOfferRepository offerRepository, IUnitOfWork unitOfWork)
    {
        _offerRepository = offerRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<ResultBase> Handle(ChangeSellableItemCommand request, CancellationToken cancellationToken)
    {
        var targetOffer = await _offerRepository.GetByIdAsync(request.OfferId, cancellationToken);
        if (targetOffer is null)
            return OfferError.NotFound;

        var isSellableItemExists = await _offerRepository.IsSellableItemExistsAsync(request.NewSellableItemId, cancellationToken);
        if (!isSellableItemExists)
            return OfferError.SellableItemNotFound;

        var changeSellableItemResult = targetOffer.ChangeSellableItem(request.NewSellableItemId);
        if (!changeSellableItemResult.IsSuccess)
            return changeSellableItemResult.Error!;

        await _offerRepository.UpdateAsync(targetOffer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResultBase.Success();
    }
}
