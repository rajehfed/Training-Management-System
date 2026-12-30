using TMS.Domain.Commercial.Order;

namespace TMS.Application.Shared.Models.DTOs.ToDtosMappers;

public static class ToOrderDto
{
    public static OrderDto MapToOrderDto(Order order)
    {
        return new OrderDto(
            order.Id,
            order.Status.Name,
            order.CreatedAt,
            order.UpdatedAt!.Value,
            order.OrderItems.Select(ord => )
            );
    }
}
