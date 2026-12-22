using TMS.Domain.Commercial.Order;

namespace TMS.Application.Shared.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<Order?> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Order order, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
    Task DeleteAsync(Order order, CancellationToken cancellationToken = default);
    Task <bool> ExistsAsync(int orderId, CancellationToken cancellationToken = default);

    Task<Order> AddOrderItemAsync(int offerId, decimal price, CancellationToken cancellationToken = default);
    Task<Order> RemoveOrderItemAsync(int orderItemId, CancellationToken cancellationToken = default);
}
