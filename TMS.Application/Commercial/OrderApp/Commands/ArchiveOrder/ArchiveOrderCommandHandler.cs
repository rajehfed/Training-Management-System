using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Shared;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.ArchiveOrder;

public class ArchiveOrderCommandHandler : IRequestHandler<ArchiveOrderCommand, ResultBase>
{
    private readonly IOrderRepository _orderRepository;

    public ArchiveOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ResultBase> Handle(ArchiveOrderCommand request, CancellationToken cancellationToken)
    {
        var targetOrder = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (targetOrder is null)
            return ResultBase.Failure(
                new ErrorBase(
                    "Not Found",
                    "Cannot Found the target Order",
                    ErrorType.NotFoundError));

        ResultBase result = targetOrder.ArchiveOrder();

        if (!result.IsSuccess)
            return result.Error!;

        await _orderRepository.UpdateAsync(targetOrder, cancellationToken);
        return ResultBase.Success();
    }
}
