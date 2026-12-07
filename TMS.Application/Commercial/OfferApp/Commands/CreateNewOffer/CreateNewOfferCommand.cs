using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.CreateNewOffer;

public record CreateNewOfferCommand(int SellableItemId, decimal ProductPrice) : IRequest<ResultBase>;