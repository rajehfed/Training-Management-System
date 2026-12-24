using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.CreateNewOrder;

public record CreateNewOrderCommand(int StudentId) : IRequest<ResultBase>;