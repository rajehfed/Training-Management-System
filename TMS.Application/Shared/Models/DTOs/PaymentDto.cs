namespace TMS.Application.Shared.Models.DTOs;

public record PaymentDto(
    int Id,
    int OrderId,
    decimal Amount,
    string Status,
    string TransactionReference,
    DateTime CreatedAt,
    DateTime CompletedAt);
