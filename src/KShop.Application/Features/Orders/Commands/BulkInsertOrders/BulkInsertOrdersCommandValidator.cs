using FluentValidation;

namespace KShop.Application.Features.Orders.Commands.BulkInsertOrders;

public sealed class BulkInsertOrdersCommandValidator : AbstractValidator<BulkInsertOrdersCommand>
{
    public BulkInsertOrdersCommandValidator()
    {
        RuleFor(x => x.Orders).NotEmpty();

        RuleForEach(x => x.Orders).ChildRules(order =>
        { 
            order.RuleFor(o => o.Items).NotEmpty();
            order.RuleForEach(o => o.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId).NotEmpty();
                item.RuleFor(i => i.Quantity).GreaterThan(0);
            });
        });
    }
}
