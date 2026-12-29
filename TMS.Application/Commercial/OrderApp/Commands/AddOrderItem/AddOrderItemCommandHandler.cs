using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.AddOrderItem;

public class AddOrderItemCommandHandler : IRequestHandler<AddOrderItemCommand, ResultBase>
{
    private readonly IOrderRepository _orderRepository;

    public AddOrderItemCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ResultBase> Handle(AddOrderItemCommand request, CancellationToken cancellationToken)
    {
        var targetOrder = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (targetOrder is null)
            return ResultBase.Failure(
                new ErrorBase(
                    "Not Found",
                    "Cannot Found the target Order",
                    ErrorType.NotFoundError));

        ResultBase result = targetOrder.AddItem(request.OfferId, request.Price);

        if (!result.IsSuccess)
            return result.Error!;

        await _orderRepository.AddOrderItemAsync(request.OrderId, request.OfferId, request.Price, cancellationToken);
        return ResultBase.Success();
    }
}
