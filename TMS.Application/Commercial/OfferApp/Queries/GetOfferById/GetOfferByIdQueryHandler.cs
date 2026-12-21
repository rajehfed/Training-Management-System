using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;
using TMS.Application.Shared.Models.DTOs.ToDtosMappers;
using TMS.Domain.Commercial.Offer;

namespace TMS.Application.Commercial.OfferApp.Queries.GetOfferById;

public class GetOfferByIdQueryHandler : IRequestHandler<GetOfferByIdQuery, OfferDto?>
{
    private readonly IOfferRepository _offerRepository;
    public GetOfferByIdQueryHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }
    public async Task<OfferDto?> Handle(GetOfferByIdQuery request, CancellationToken cancellationToken)
    {
        var offer = await _offerRepository.GetByIdAsync(request.OfferId, cancellationToken);

        if (offer is null)
            return null;

        return ToOfferDto.MapToOfferDto(offer!);
    }
}
