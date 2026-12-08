using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Offer;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.ArchiveOffer;

public class ArchiveOfferCommandHandler : IRequestHandler<ArchiveOfferCommand, ResultBase>
{
    private readonly IOfferRepository _offerRepository;

    public ArchiveOfferCommandHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }

    public async Task<ResultBase> Handle(ArchiveOfferCommand request, CancellationToken cancellationToken)
    {
        var result = await _offerRepository.GetByIdAsync(offerId: request.OfferId, cancellationToken);
        if (result is null)
            return OfferError.NotFound;

        var archiveResult = result.ArchivingOffer();
        if (!archiveResult.IsSuccess)
            return archiveResult.Error!;

        await _offerRepository.UpdateAsync(result, cancellationToken);
        return ResultBase.Success();
    }
}
