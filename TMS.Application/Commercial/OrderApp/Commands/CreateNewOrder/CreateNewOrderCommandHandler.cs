using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Order;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.CreateNewOrder;

public class CreateNewOrderCommandHandler : IRequestHandler<CreateNewOrderCommand, ResultBase>
{
    private readonly IOrderRepository _orderRepository;

    public CreateNewOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<ResultBase> Handle(CreateNewOrderCommand request, CancellationToken cancellationToken)
    {
        var order = Order.CreateOrder(request.StudentId);

        if(order.IsSuccess)
        {
            await _orderRepository.AddAsync(order.Value!, cancellationToken);
            return ResultBase.Success();
        }

        return ResultBase.Failure(order.Error!);
    }
}
