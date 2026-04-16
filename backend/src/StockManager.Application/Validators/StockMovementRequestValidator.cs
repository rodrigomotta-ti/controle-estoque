using FluentValidation;
using StockManager.Application.Contracts.StockMovements;

namespace StockManager.Application.Validators;

public sealed class StockMovementRequestValidator : AbstractValidator<CreateStockMovementRequest>
{
    public StockMovementRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0);

        RuleFor(x => x.Reason)
            .MaximumLength(250);
    }
}
