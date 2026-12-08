using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Commercial.OfferApp.Queries.GetOffersBySellableItemId;

public record GetOffersBySellableItemIdQuery(int SellableItemId) : IRequest<IReadOnlyList<OfferDto>>;