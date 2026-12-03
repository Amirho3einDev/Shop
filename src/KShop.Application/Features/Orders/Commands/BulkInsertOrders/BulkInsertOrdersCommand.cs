using KShop.Application.Features.Orders.DTOs;
using MediatR;

namespace KShop.Application.Features.Orders.Commands.BulkInsertOrders; 
public class BulkInsertOrdersCommand : IRequest<List<long>>
{
	public List<BulkOrderRequest> Orders { get; set; }
}