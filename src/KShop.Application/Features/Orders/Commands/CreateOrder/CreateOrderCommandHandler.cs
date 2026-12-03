using FluentValidation;
using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using MediatR;

namespace KShop.Application.Features.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, long>
{
	private readonly ICustomerRepository _customers;
	private readonly IProductRepository _products;
	private readonly IOrderRepository _orders;
	private readonly IUnitOfWork _unitOfWork;
	private readonly ICurrentUserService _currentUser;

	private static readonly object _stockLock = new();

	public CreateOrderCommandHandler(ICustomerRepository customers, IProductRepository products, IOrderRepository orders, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
	{
		_customers = customers;
		_products = products;
		_orders = orders;
		_unitOfWork = unitOfWork;
		_currentUser = currentUser;
	}

	public async Task<long> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
	{
		var user = await _currentUser.GetCurrentUserAsync();
		if (user.CustomerId is null)
			throw new ValidationException("امکان ثبت سفارش برای ادمین وجود ندارد");


		var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
		var products = await _products.GetByIdsAsync(productIds);
		var items = new List<OrderItem>();

		if (request.Items.Any(z => !products.Select(x => x.Id).Contains(z.ProductId)))
			throw new ValidationException("کالا یافت نشد!");


		foreach (var grouped in request.Items.GroupBy(i => i.ProductId))
		{
			var product = products.First(x => x.Id == grouped.Key);
			var quantity = grouped.Sum(i => i.Quantity);

			lock (_stockLock)
			{
				if (product.StockQuantity < quantity)
					throw new ValidationException("موجودی کالا کافی نیست!");
			}

			product.StockQuantity = product.StockQuantity - quantity;

			items.Add(new OrderItem() { ProductId = product.Id, Quantity = quantity, UnitPrice = product.Price, LineTotal = quantity * product.Price });
			 
		}
		var order = new Order() { CustomerId = user.CustomerId.Value, Items = items, Status = OrderStatus.Pending, TotalAmount = items.Sum(x => x.LineTotal) };
		await _orders.AddAsync(order);
		await _unitOfWork.SaveChangesAsync();
		return order.Id;
	}
}
