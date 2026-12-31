using FluentValidation;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Create;

public sealed class CreateRoomAmentitiesCommandValidator : AbstractValidator<CreateRoomAmentitiesCommand>
{
	public CreateRoomAmentitiesCommandValidator()
	{
		RuleFor(a => a.Name)
			.NotEmpty().WithMessage("Name is required.")
			.MaximumLength(100);

		RuleFor(a => a.Description)
			.NotEmpty().WithMessage("Description is required.")
			.MaximumLength(500);
	}
}