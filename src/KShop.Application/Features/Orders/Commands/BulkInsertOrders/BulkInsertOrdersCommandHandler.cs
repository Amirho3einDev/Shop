using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace KShop.Application.Features.Orders.Commands.BulkInsertOrders;

public sealed class BulkInsertOrdersCommandHandler : IRequestHandler<BulkInsertOrdersCommand, List<long>>
{
	private readonly ICustomerRepository _customers;
	private readonly IProductRepository _products;
	private readonly IOrderRepository _orders;
	private readonly IUnitOfWork _unitOfWork;
	private readonly ICurrentUserService _currentUser;

	public BulkInsertOrdersCommandHandler(ICustomerRepository customers, IProductRepository products, IOrderRepository orders, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
	{
		_customers = customers;
		_products = products;
		_orders = orders;
		_unitOfWork = unitOfWork;
		_currentUser = currentUser;
	}

	public async Task<List<long>> Handle(BulkInsertOrdersCommand request, CancellationToken cancellationToken)
	{
		var user = await _currentUser.GetCurrentUserAsync();
		if (user.CustomerId is null)
			throw new ValidationException("امکان ثبت سفارش برای ادمین وجود ندارد");

		var productIds = request.Orders.SelectMany(o => o.Items).Select(i => i.ProductId).Distinct().ToList();
		var products = await _products.GetByIdsAsync(productIds);
		var productsById = products.ToDictionary(p => p.Id);

		var orders = new List<Order>(request.Orders.Count);
		foreach (var draft in request.Orders)
		{
			var items = new List<OrderItem>();

			foreach (var grouped in draft.Items.GroupBy(i => i.ProductId))
			{
				var product = products.First(x => x.Id == grouped.Key);
				var quantity = grouped.Sum(i => i.Quantity);

				items.Add(new OrderItem() { Id = product.Id, Quantity = quantity, UnitPrice = product.Price, LineTotal = quantity * product.Price });
			}

			var order = new Order() { CustomerId = user.CustomerId.Value, Items = items, Status = OrderStatus.Pending, TotalAmount = items.Sum(x => x.LineTotal) };
		}

		await _orders.BulkInsertAsync(orders);
		await _unitOfWork.SaveChangesAsync();

		return orders.Select(o => o.Id).ToList();
	}
}
