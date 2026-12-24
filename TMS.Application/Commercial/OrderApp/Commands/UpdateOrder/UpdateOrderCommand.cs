using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.UpdateOrder;

public record UpdateOrderCommand(
    int OrderId,
    int StudentId,
    decimal PurchasedPrice
) : IRequest<ResultBase>;
