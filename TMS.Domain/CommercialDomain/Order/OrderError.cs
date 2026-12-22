using TMS.Domain.Shared;

namespace TMS.Domain.Commercial.Order;

public static class OrderError
{
    public static readonly ErrorBase InvalidStatus = ErrorBase.Validation(
        "Order.InvalidStatus",
        "The order status is not valid");
    public static readonly ErrorBase InvalidOfferId = ErrorBase.Validation(
        "Order.InvalidOfferId",
        "The order id is not valid");
    public static readonly ErrorBase InvalidPrice = ErrorBase.Validation(
        "Order.InvalidPrice",
        "The order price is not valid");
    public static readonly ErrorBase AlreadyCancelled = ErrorBase.Conflict(
        "Order.AlreadyCancelled",
        "The Order is already Cancelled");
    public static readonly ErrorBase AlreadyArchived = ErrorBase.Conflict(
        "Order.AlreadyArchived",
        "The Order is already Archived");
    public static readonly ErrorBase PaymentNotCompleted = ErrorBase.Validation(
        "Order.PaymentNotCompleted",
        "The payment is not completed");
    public static readonly ErrorBase PaymentFailed = ErrorBase.Validation(
        "Order.PaymentFailed",
        "The payment is failed");
    public static readonly ErrorBase AlreadyComplleted = ErrorBase.Validation(
        "Order.AlreadyComplleted",
        "The Order is already complleted");
    public static readonly ErrorBase OfferAlreadyInOrder = ErrorBase.Conflict(
        "Order.OfferAlreadyInOrder",
        "The offer is already is in the order");
    public static readonly ErrorBase ItemNotFoundInOrder = ErrorBase.NotFound(
        "Order.ItemNotFoundInOrder",
        "The item is not found in the orders list");
    public static readonly ErrorBase CannotCompleteEmptyOrder = ErrorBase.Validation(
        "Order.CannotCompleteEmptyOrder",
        "Cannot complete empty order");
    public static readonly ErrorBase InvalidStudentId = ErrorBase.Validation(
        "Order.InvalidStudentId",
        "The student id is not valid");
}
