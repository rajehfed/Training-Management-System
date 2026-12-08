using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Offer;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.ChangePrice;

public class ChangePriceCommandHandler : IRequestHandler<ChangePriceCommand, ResultBase>
{
    private readonly IOfferRepository _offerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangePriceCommandHandler(IOfferRepository offerRepository, IUnitOfWork unitOfWork)
    {
        _offerRepository = offerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResultBase> Handle(ChangePriceCommand request, CancellationToken cancellationToken)
    {
        var targetOffer = await _offerRepository.GetByIdAsync(request.OfferId, cancellationToken);
        if(targetOffer is null)
            return OfferError.NotFound;

        var changePriceResult = targetOffer.ChangePrice(request.NewPrice);
        if (!changePriceResult.IsSuccess)
            return changePriceResult.Error!;

        await _offerRepository.UpdateAsync(targetOffer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResultBase.Success();
    }
}
