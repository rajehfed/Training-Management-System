using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Commercial.OfferApp.Queries.GetAllOffers;

public record GetAllOffersQuery() : IRequest<IReadOnlyList<OfferDto>>;