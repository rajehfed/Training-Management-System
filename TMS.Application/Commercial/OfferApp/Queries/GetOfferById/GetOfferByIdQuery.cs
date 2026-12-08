using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Commercial.OfferApp.Queries.GetOfferById;

public record GetOfferByIdQuery(int OfferId) : IRequest<OfferDto?>;