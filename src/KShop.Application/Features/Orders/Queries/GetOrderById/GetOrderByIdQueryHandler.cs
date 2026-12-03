using FluentValidation;
using KShop.Application.Features.Orders.Commands.GetOrderById;
using KShop.Application.Features.Orders.DTOs;
using KShop.Domain.Interfaces;
using MediatR;

namespace KShop.Application.Features.Orders.Queries.GetOrderById;

public sealed class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IOrderRepository _orders;
    private readonly ICurrentUserService _currentUser;

    public GetOrderByIdQueryHandler(IOrderRepository orders, ICurrentUserService currentUser)
    {
        _orders = orders;
        _currentUser = currentUser;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _currentUser.GetCurrentUserAsync();
        var order = await _orders.GetAggregateById(request.OrderId);

        if (order is null)
            throw new ValidationException("سفارش یافت نشد!");

        if ( user.Role != "Admin" && user.CustomerId != order.CustomerId)
        {
            throw new ValidationException("شما فقط قادر به دیدن سفارشات خود می باشید!");
        }

        return new OrderDto()
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            CustomerName = order.Customer.FullName,
            Items = order.Items.Select(x => new OrderItemDto() { LineTotal = x.LineTotal, ProductId = x.ProductId, ProductName = x.Product.Name, Quantity = x.Quantity, UnitPrice = x.UnitPrice }).ToList()
        };
    }
}
