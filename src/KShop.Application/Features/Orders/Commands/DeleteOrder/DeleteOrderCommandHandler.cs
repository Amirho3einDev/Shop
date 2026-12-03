using FluentValidation;
using KShop.Domain.Interfaces;
using MediatR;

namespace KShop.Application.Features.Orders.Commands.DeleteOrder;

public sealed class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand>
{
	private readonly IOrderRepository _orders;
	private readonly IUnitOfWork _unitOfWork;
	private readonly ICurrentUserService _currentUser;

	public DeleteOrderCommandHandler(IOrderRepository orders, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
	{
		_orders = orders;
		_unitOfWork = unitOfWork;
		_currentUser = currentUser;
	}

	public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
	{
		var user = await _currentUser.GetCurrentUserAsync();

		if (user.Role != "Admin")
			throw new ValidationException("شما دسترسی حذف ندارید!");

		var order = await _orders.GetByIdAsync(request.OrderId);

		if (order is null)
			throw new ValidationException("سفارش یافت نشد!");

		_orders.Remove(order);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
	}
}
