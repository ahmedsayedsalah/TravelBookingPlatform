using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Bookings;

public static class BookingErrors
{
	public static readonly Error RoomRequired =
		Error.Validation("Booking.RoomRequired", "Room is required.");

	public static readonly Error UserRequired =
		Error.Validation("Booking.UserRequired", "User is required.");

	public static readonly Error InvalidPrice =
		Error.Validation("Booking.InvalidPrice", "Booking price must be greater than zero.");

	public static readonly Error InvalidDateRange =
		Error.Validation("Booking.InvalidDateRange", "Check-out date must be later than check-in date.");

	public static readonly Error CheckInBeforeBookingDate =
		Error.Validation("Booking.CheckInBeforeBookingDate", "Check-in date cannot be earlier than the booking date.");

	public static readonly Error OverlappingBooking =
		Error.Conflict("Booking.Overlapping", "The room is already booked for the selected dates.");

	public static readonly Error CannotCancelCompletedBooking =
		Error.Conflict("Booking.CannotCancel", "Completed or past bookings cannot be cancelled.");

	public static readonly Error NotFound =
		Error.NotFound("Booking.NotFound", "Booking was not found.");
}