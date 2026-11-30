using Evently.Common.Application.Messaging;

namespace Evently.Modules.Ticketing.Application.Orders.CreateOrder;

public record CreateOrderCommand(Guid CustomerId) : ICommand;