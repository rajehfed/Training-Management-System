using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.CompleteOrder;

public record CompleteOrderCommand(int OrderId) : IRequest<ResultBase>;
