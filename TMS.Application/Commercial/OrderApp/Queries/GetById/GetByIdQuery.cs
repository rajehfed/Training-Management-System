using MediatR;
using TMS.Application.Shared.Models.DTOs;

namespace TMS.Application.Commercial.OrderApp.Queries.GetById;

public record GetByIdQuery(int OrderId) : IRequest<OrderDto>;
