using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Hotel;

public static class HotelErrors
{
	public static readonly Error CityRequired =
		Error.Validation("Hotel.CityRequired", "City is required.");

	public static readonly Error OwnerRequired =
		Error.Validation("Hotel.OwnerRequired", "Owner is required.");

	public static readonly Error NameRequired =
		Error.Validation("Hotel.NameRequired", "Hotel name is required.");

	public static readonly Error InvalidRating =
		Error.Validation("Hotel.InvalidRating", "Rating must be between 0 and 5.");

	public static readonly Error StreetAddressRequired =
		Error.Validation("Hotel.StreetAddressRequired", "Street address is required.");

	public static readonly Error DescriptionRequired =
		Error.Validation("Hotel.DescriptionRequired", "Description is required.");

	public static readonly Error InvalidPhoneNumber =
		Error.Validation("Hotel.InvalidPhoneNumber", "Phone number must be 7–15 digits and may start with '+'.");

	public static readonly Error InvalidFloorsNumber =
		Error.Validation("Hotel.InvalidFloorsNumber", "Floors number must be greater than 0.");

	public static readonly Error HotelExists =
		Error.Conflict("Hotel.AlreadyExists", "A hotel with this name already exists in this city.");

	public static readonly Error CannotDeleteHotelWithBookings =
		Error.Conflict("Hotel.CannotDelete", "Hotel cannot be deleted because it has existing room types or bookings.");

	public static readonly Error NotFound =
		Error.NotFound("Hotel.NotFound", "Hotel was not found.");
}