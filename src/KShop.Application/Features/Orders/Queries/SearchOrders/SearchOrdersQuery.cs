using KShop.Application.Core.DTOs;
using KShop.Application.Features.Orders.DTOs;
using KShop.Domain.Entities;
using MediatR;

namespace KShop.Application.Features.Orders.Queries.SearchOrders;

public class SearchOrdersQuery : IRequest<PagedResult<OrderSummaryDto>>
{
	public long? CustomerId { get; set; }
	public OrderStatus? Status { get; set; }
	public DateTime? From { get; set; }
	public DateTime? To { get; set; }
	public int Page { get; set; } = 1;
	public int PageSize { get; set; } = 20;
}