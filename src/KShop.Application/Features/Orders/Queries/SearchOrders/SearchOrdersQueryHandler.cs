using KShop.Application.Core.DTOs;
using KShop.Application.Features.Orders.DTOs;
using KShop.Application.Features.Orders.Queries.SearchOrders;
using KShop.Domain.Interfaces;
using MediatR;

namespace KavoshShop.Application.Orders.Queries.SearchOrders;

public sealed class SearchOrdersQueryHandler : IRequestHandler<SearchOrdersQuery, PagedResult<OrderSummaryDto>>
{
    private readonly IOrderRepository _orders;
    private readonly ICurrentUserService _currentUser;

    public SearchOrdersQueryHandler(IOrderRepository orders, ICurrentUserService currentUser)
    {
        _orders = orders;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<OrderSummaryDto>> Handle(SearchOrdersQuery request, CancellationToken cancellationToken)
    {
        var user = await _currentUser.GetCurrentUserAsync();
        
        return await _orders.SearchAsync(
			request.CustomerId,
            request.Status,
            request.From,
            request.To,
            request.Page,
            request.PageSize
            );
    }
}
