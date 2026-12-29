using MediatR;
using TMS.Domain.Shared.Results;

namespace TMS.Application.Commercial.OrderApp.Commands.ArchiveOrder;

public record ArchiveOrderCommand(int OrderId) : IRequest<ResultBase>;