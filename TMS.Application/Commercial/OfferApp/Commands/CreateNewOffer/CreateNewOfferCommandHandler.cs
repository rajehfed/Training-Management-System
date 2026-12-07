using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Offer;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.CreateNewOffer;

public class CreateNewOfferCommandHandler : IRequestHandler<CreateNewOfferCommand, ResultBase>
{
    private readonly IOfferRepository _offerRepository;
    private readonly IUnitOfWork _unitOfWork;
    public CreateNewOfferCommandHandler(IOfferRepository offerRepository, IUnitOfWork unitOfWork)
    {
        _offerRepository = offerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResultBase> Handle(CreateNewOfferCommand request, CancellationToken cancellationToken)
    {
        var offer = Offer.CreateOffer(request.SellableItemId, request.ProductPrice);

        await _offerRepository.AddAsync(offer.Value!, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResultBase.Success();
    }
}
