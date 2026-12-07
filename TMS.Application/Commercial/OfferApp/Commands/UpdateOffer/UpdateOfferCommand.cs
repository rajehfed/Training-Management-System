using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.UpdateOffer;

public record UpdateOfferCommand(
    int OfferId,
    int SellableItemId,
    decimal ProductPrice) : IRequest<ResultBase>;
