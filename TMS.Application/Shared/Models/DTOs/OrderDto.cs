namespace TMS.Application.Shared.Models.DTOs;

public record OrderItemDto(int Id, int OrderId, decimal PurchasedPrice);

public record OrderDto
(
    int Id,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyCollection<OrderItemDto> Items
);
