using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Offer;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.PublishOffer;

public class PublishOfferCommandHandler : IRequestHandler<PublishOfferCommand, ResultBase>
{
    private readonly IOfferRepository _offerRepository;

    public PublishOfferCommandHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }

    public async Task<ResultBase> Handle(PublishOfferCommand request, CancellationToken cancellationToken)
    {
        var targetOffer = await _offerRepository.GetByIdAsync(request.OfferId, cancellationToken);

        if (targetOffer is null)
            return OfferError.NotFound;

        var result = targetOffer.PublishOffer();
        if (!result.IsSuccess)
            return result.Error!;

        await _offerRepository.UpdateAsync(targetOffer, cancellationToken);
        return ResultBase.Success();
    }
}
