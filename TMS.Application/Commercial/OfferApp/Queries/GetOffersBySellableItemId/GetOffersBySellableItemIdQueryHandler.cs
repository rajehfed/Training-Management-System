using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;
using TMS.Application.Shared.Models.DTOs.ToDtosMappers;

namespace TMS.Application.Commercial.OfferApp.Queries.GetOffersBySellableItemId;

public class GetOffersBySellableItemIdQueryHandler : IRequestHandler<GetOffersBySellableItemIdQuery, IReadOnlyList<OfferDto>>
{
    private readonly IOfferRepository _offerRepository;

    public GetOffersBySellableItemIdQueryHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }

    public async Task<IReadOnlyList<OfferDto>> Handle(
        GetOffersBySellableItemIdQuery request,
        CancellationToken cancellationToken)
    {
        var offers = await _offerRepository.GetBySellableItemIdAsync(
            request.SellableItemId, 
            cancellationToken);

        if (offers is null || offers.Count == 0)
            return [];

        return [.. offers
            .Where(o => o is not null)
            .Select(ToOfferDto.MapToOfferDto)];
    }
}
