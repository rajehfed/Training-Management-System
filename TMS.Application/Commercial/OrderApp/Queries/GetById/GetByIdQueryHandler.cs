using MediatR;
using TMS.Application.Shared.Interfaces;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Commercial.OrderApp.Queries.GetById;

public class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, OrderDto>
{
    private readonly IOrderRepository _orderRepository;

    public GetByIdQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        return request is null ? null : ;
    }
}
