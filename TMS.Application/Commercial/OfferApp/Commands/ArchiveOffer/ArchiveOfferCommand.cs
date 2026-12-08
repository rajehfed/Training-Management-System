using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.ArchiveOffer;

public record ArchiveOfferCommand(int OfferId) : IRequest<ResultBase>;
