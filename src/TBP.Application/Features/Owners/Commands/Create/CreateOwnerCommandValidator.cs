using FluentValidation;

namespace TBP.Application.Features.Owners.Commands.Create;

public sealed class CreateOwnerCommandValidator : AbstractValidator<CreateOwnerCommand>
{
	public CreateOwnerCommandValidator()
	{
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
			.MaximumLength(20)
			.Matches(@"^\+?\d{7,15}$").WithMessage("Phone number format is invalid.");
	}
}