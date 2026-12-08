using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.ChangePrice;

public record ChangePriceCommand(int OfferId, decimal NewPrice) : IRequest<ResultBase>;