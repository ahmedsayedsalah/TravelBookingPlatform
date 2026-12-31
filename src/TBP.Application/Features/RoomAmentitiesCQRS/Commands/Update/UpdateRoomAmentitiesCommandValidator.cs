using FluentValidation;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Update;

public sealed class UpdateRoomAmentitiesCommandValidator : AbstractValidator<UpdateRoomAmentitiesCommand>
{
	public UpdateRoomAmentitiesCommandValidator()
	{
		RuleFor(a => a.Id)
			.NotEmpty().WithMessage("Room amenity id is required.");

		RuleFor(a => a.Name)
			.NotEmpty().WithMessage("Name is required.")
			.MaximumLength(100);

		RuleFor(a => a.Description)
			.NotEmpty().WithMessage("Description is required.")
			.MaximumLength(500);
	}
}