using FluentValidation;

namespace TBP.Application.Features.Discounts.Commands.Delete;

public sealed class DeleteDiscountCommandValidator : AbstractValidator<DeleteDiscountCommand>
{
	public DeleteDiscountCommandValidator()
	{
		RuleFor(d => d.Id)
			.NotEmpty().WithMessage("Discount id is required.");
	}
}