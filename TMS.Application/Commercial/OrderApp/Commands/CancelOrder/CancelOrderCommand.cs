using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.CancelOrder;

public record CancelOrderCommand(int OrderId) : IRequest<ResultBase>;
