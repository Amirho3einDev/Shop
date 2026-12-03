using FluentValidation;
using KShop.Domain.Interfaces;
using MediatR;

namespace KShop.Application.Features.Orders.Commands.ChangeOrderStatus;

public sealed class ChangeOrderStatusCommandHandler : IRequestHandler<ChangeOrderStatusCommand>
{
	private readonly IOrderRepository _orders;
	private readonly IProductRepository _products;
	private readonly IUnitOfWork _unitOfWork;
	private readonly ICurrentUserService _currentUser;

	public ChangeOrderStatusCommandHandler(IOrderRepository orders, IProductRepository products, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
	{
		_orders = orders;
		_products = products;
		_unitOfWork = unitOfWork;
		_currentUser = currentUser;
	}

	public async Task Handle(ChangeOrderStatusCommand request, CancellationToken cancellationToken)
	{
		var user = await _currentUser.GetCurrentUserAsync();
		var order = await _orders.GetAggregateById(request.OrderId);

		if (user.Role != "Admin")
		{
			throw new ValidationException("شما دسترسی تغییر وضعیت سفارش را ندارید!");
		}

		order.ChangeStatus(request.Status);
		await _unitOfWork.SaveChangesAsync(ct);

	}
}
