using FluentValidation;

namespace TBP.Application.Features.Cities.Commands.Update;

public sealed class UpdateCityCommandValidator : AbstractValidator<UpdateCityCommand>
{
	public UpdateCityCommandValidator()
	{
		RuleFor(c => c.Id)
			.NotEmpty().WithMessage("City id is required.");

		RuleFor(c => c.Name)
			.NotEmpty().WithMessage("Name is required.")
			.MaximumLength(100);

		RuleFor(c => c.CountryName)
			.NotEmpty().WithMessage("Country name is required.")
			.MaximumLength(100);

		RuleFor(c => c.CountryCode)
			.NotEmpty().WithMessage("Country code is required.")
			.Length(2).WithMessage("Country code must be a 2-letter ISO code.")
			.Matches("^[A-Za-z]{2}$").WithMessage("Country code must contain letters only.");

		RuleFor(c => c.PostCode)
			.NotEmpty().WithMessage("Post code is required.")
			.MaximumLength(20);
	}
}