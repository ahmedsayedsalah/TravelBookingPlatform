using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Bookings;

public static class RoomErrors
{
	public static readonly Error RoomTypeRequired =
		Error.Validation("Room.RoomTypeRequired", "Room type is required.");

	public static readonly Error InvalidAdultsCapacity =
		Error.Validation("Room.InvalidAdultsCapacity", "Adults capacity must be greater than zero.");

	public static readonly Error InvalidChildrenCapacity =
		Error.Validation("Room.InvalidChildrenCapacity", "Children capacity cannot be negative.");

	public static readonly Error ViewRequired =
		Error.Validation("Room.ViewRequired", "Room view is required.");

	public static readonly Error InvalidRating =
		Error.Validation("Room.InvalidRating", "Rating must be between 0 and 5.");

	public static readonly Error RoomExists =
		Error.Conflict("Room.AlreadyExists", "A room with these details already exists.");

	public static readonly Error CannotDeleteRoomWithBookings =
		Error.Conflict("Room.CannotDelete", "Room cannot be deleted because it has existing bookings.");

	public static readonly Error NotFound =
		Error.NotFound("Room.NotFound", "Room was not found.");
}