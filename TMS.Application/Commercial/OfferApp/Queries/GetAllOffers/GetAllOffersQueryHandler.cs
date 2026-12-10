using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;
using TMS.Application.Shared.Models.DTOs.ToDtosMappers;

namespace TMS.Application.Commercial.OfferApp.Queries.GetAllOffers;

public class GetAllOffersQueryHandler : IRequestHandler<GetAllOffersQuery, IReadOnlyList<OfferDto>>
{
    private readonly IOfferRepository _offerRepository;
    public GetAllOffersQueryHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }
    public async Task<IReadOnlyList<OfferDto>> Handle(GetAllOffersQuery request, CancellationToken cancellationToken)
    {
        var offers = await _offerRepository.GetAllAsync(cancellationToken);
        return [.. offers.Select(o => ToOfferDto.MapToOfferDto(o))];
    }
}

