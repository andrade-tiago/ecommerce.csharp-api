using FluentValidation;

namespace Application.Features.Product.ListProductsWithStockPaged;

public class ListProductsWithStockPagedQueryValidator : AbstractValidator<ListProductsWithStockPagedQuery>
{
    public ListProductsWithStockPagedQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page number must be a positive number.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page size must be a positive number.");
    }
}
