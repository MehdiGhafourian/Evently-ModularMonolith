using Evently.Common.Domain;

namespace Evently.Modules.Ticketing.Domain.Orders;

public static class OrderErrors
{
    public static Error NotFound(Guid orderId) =>
        Error.NotFound("Order.NotFound", $"The Order with the identifier {orderId} was not found");

    public static readonly Error TicketsAlreadyIssues = Error.Problem(
        "Order.TicketAlreadyIssued",
        "The tickets for this order were already issued");
}