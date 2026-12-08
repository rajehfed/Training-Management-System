using TMS.Domain.Commercial.Offer;

namespace TMS.Application.Shared.Models.DTOs.ToDtosMappers;

public static class ToOfferDto
{
    public static OfferDto MapToOfferDto(Offer offer)
    {
        return new OfferDto(
            offer.Id,
            offer.SellableItemId,
            offer.ProductPrice,
            offer.Status.Name,
            offer.CreatedAt,
            offer.UpdatedAt);
    }
}
