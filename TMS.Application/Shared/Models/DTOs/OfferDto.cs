namespace TMS.Application.Shared.Models.DTOs;

public record OfferDto(
    int OfferId,
    int SellableItemId,
    decimal ProductPrice,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);