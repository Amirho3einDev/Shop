using MediatR;

namespace KShop.Application.Features.Orders.Commands.DeleteOrder;

public sealed record DeleteOrderCommand(long OrderId) : IRequest;
