using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Offer;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.InDraftOffer;

public class InDraftOfferCommandHandler : IRequestHandler<InDraftOfferCommand, ResultBase>
{
    private readonly IOfferRepository _offerRepository;
    public InDraftOfferCommandHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }
    public async Task<ResultBase> Handle(InDraftOfferCommand request, CancellationToken cancellationToken)
    {
        var targetOffer = await _offerRepository.GetByIdAsync(request.OfferId, cancellationToken);
        if (targetOffer is null)
            return OfferError.NotFound;

        var result = targetOffer.InDraftOffer();
        if (!result.IsSuccess)
            return result.Error!;

        await _offerRepository.UpdateAsync(targetOffer, cancellationToken);
        return ResultBase.Success();
    }
}
