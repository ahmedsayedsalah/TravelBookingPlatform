using FluentValidation;

namespace TBP.Application.Features.Hotels.Commands.Create;

public sealed class CreateHotelCommandValidator : AbstractValidator<CreateHotelCommand>
{
    public CreateHotelCommandValidator()
    {
        RuleFor(h => h.CityId)
            .NotEmpty().WithMessage("City id is required.");

        RuleFor(h => h.OwnerId)
            .NotEmpty().WithMessage("Owner id is required.");

        RuleFor(h => h.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(150);

        RuleFor(h => h.Rating)
            .InclusiveBetween(0, 5).WithMessage("Rating must be between 0 and 5.");

        RuleFor(h => h.StreetAddress)
            .NotEmpty().WithMessage("Street address is required.")
            .MaximumLength(200);

        RuleFor(h => h.Description)
            .MaximumLength(1000);

        RuleFor(h => h.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20)
            .Matches(@"^\+?\d{7,15}$").WithMessage("Phone number format is invalid.");

        RuleFor(h => h.FloorsNumber)
            .GreaterThan(0).WithMessage("Floors number must be greater than 0.");
    }
}