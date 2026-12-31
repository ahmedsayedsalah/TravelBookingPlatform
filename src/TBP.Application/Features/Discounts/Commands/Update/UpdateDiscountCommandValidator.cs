using FluentValidation;

namespace TBP.Application.Features.Discounts.Commands.Update;

public sealed class UpdateDiscountCommandValidator : AbstractValidator<UpdateDiscountCommand>
{
	public UpdateDiscountCommandValidator()
	{
		RuleFor(d => d.Id)
			.NotEmpty().WithMessage("Discount id is required.");

		RuleFor(d => d.RoomTypeId)
			.NotEmpty().WithMessage("Room type id is required.");

		RuleFor(d => d.DiscountPercentage)
			.GreaterThan(0).WithMessage("Discount percentage must be greater than 0.")
			.LessThanOrEqualTo(1).WithMessage("Discount percentage must not exceed 1.");

		RuleFor(d => d.FromDate)
			.NotEmpty().WithMessage("Start date is required.");

		RuleFor(d => d.EndDate)
			.NotEmpty().WithMessage("End date is required.")
			.GreaterThan(d => d.FromDate).WithMessage("End date must be after start date.");
	}
}