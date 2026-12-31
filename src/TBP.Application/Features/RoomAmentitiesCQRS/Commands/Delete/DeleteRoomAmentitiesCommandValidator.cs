using FluentValidation;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Delete;

public sealed class DeleteRoomAmentitiesCommandValidator : AbstractValidator<DeleteRoomAmentitiesCommand>
{
	public DeleteRoomAmentitiesCommandValidator()
	{
		RuleFor(a => a.Id)
			.NotEmpty().WithMessage("Room amenity id is required.");
	}
}