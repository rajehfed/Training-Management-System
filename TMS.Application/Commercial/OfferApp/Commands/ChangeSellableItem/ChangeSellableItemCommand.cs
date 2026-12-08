using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.ChangeSellableItem;

public record ChangeSellableItemCommand(int OfferId, int NewSellableItemId) : IRequest<ResultBase>;