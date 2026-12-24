using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.UpdateOrder;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, ResultBase>
{
    private readonly IOrderRepository _orderRepository;

    public UpdateOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ResultBase> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var orderResult = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (orderResult is null)
            return ResultBase.Failure(
                new ErrorBase(
                    "Order not found", 
                    "Cannot find order with given ID", 
                    ErrorType.NotFoundError));

        var orderUpdateResult = orderResult.

        await _orderRepository.UpdateAsync(orderResult, cancellationToken);
        return ResultBase.Success();
    }
}
