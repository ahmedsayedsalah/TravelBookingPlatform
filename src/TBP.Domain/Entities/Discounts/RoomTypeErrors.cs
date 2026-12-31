using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Discounts;

public static class RoomTypeErrors
{
	public static readonly Error HotelRequired =
		Error.Validation("RoomType.HotelRequired", "Hotel is required.");

	public static readonly Error InvalidCategory =
		Error.Validation("RoomType.InvalidCategory", "Room category is invalid.");

	public static readonly Error InvalidPricePerNight =
		Error.Validation("RoomType.InvalidPricePerNight", "Price per night must be greater than zero.");

	public static readonly Error RoomTypeExists =
		Error.Conflict("RoomType.AlreadyExists", "A room type with this category already exists for this hotel.");

	public static readonly Error CannotDeleteRoomTypeWithRooms =
		Error.Conflict("RoomType.CannotDelete", "Room type cannot be deleted because it has existing rooms.");

	public static readonly Error NotFound =
		Error.NotFound("RoomType.NotFound", "Room type was not found.");
}