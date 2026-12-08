using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OfferApp.Commands.InDraftOffer;

public record InDraftOfferCommand(int OfferId) : IRequest<ResultBase>;