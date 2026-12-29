using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.AddOrderItem;

public record AddOrderItemCommand(int OfferId, int Price) : IRequest<ResultBase>;
