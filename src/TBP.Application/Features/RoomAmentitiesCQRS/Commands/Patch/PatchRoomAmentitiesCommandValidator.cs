using FluentValidation;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Patch;

public sealed class PatchRoomAmentitiesCommandValidator : AbstractValidator<PatchRoomAmentitiesCommand>
{
	public PatchRoomAmentitiesCommandValidator()
	{
		RuleFor(a => a.Id)
			.NotEmpty().WithMessage("Room amenity id is required.");

		When(a => a.Name is not null, () =>
		{
			RuleFor(a => a.Name)
				.NotEmpty().WithMessage("Name cannot be empty.")
				.MaximumLength(100);
		});

		When(a => a.Description is not null, () =>
		{
			RuleFor(a => a.Description)
				.NotEmpty().WithMessage("Description cannot be empty.")
				.MaximumLength(500);
		});
	}
}