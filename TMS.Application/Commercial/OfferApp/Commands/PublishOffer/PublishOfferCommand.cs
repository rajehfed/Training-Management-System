using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.PublishOffer;

public record PublishOfferCommand(int OfferId) : IRequest<ResultBase>;
