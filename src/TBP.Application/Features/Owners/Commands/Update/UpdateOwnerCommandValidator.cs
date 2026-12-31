using FluentValidation;

namespace TBP.Application.Features.Owners.Commands.Update;

public sealed class UpdateOwnerCommandValidator : AbstractValidator<UpdateOwnerCommand>
{
	public UpdateOwnerCommandValidator()
	{
		RuleFor(o => o.Id)
			.NotEmpty().WithMessage("Owner id is required.");

		RuleFor(o => o.FirstName)
			.NotEmpty().WithMessage("First name is required.")
			.MaximumLength(100);

		RuleFor(o => o.LastName)
			.NotEmpty().WithMessage("Last name is required.")
			.MaximumLength(100);

		RuleFor(o => o.Email)
			.NotEmpty().WithMessage("Email is required.")
			.MaximumLength(256)
			.EmailAddress().WithMessage("Invalid email format.");

		RuleFor(o => o.PhoneNumber)
			.NotEmpty().WithMessage("Phone number is required.")
			.Matches(@"^\+?\d{7,15}$").WithMessage("Phone number format is invalid.");
	}
}