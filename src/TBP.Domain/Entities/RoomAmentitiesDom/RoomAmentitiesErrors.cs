using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.RoomAmentitiesDom;

public static class RoomAmenitiesErrors
{
	public static readonly Error NameRequired =
		Error.Validation("RoomAmenity.NameRequired", "Amenity name is required.");

	public static readonly Error DescriptionRequired =
		Error.Validation("RoomAmenity.DescriptionRequired", "Amenity description is required.");

	public static readonly Error AmenityExists =
		Error.Conflict("RoomAmenity.AlreadyExists", "A room amenity with this name already exists.");

	public static readonly Error CannotDeleteAmenityInUse =
		Error.Conflict("RoomAmenity.CannotDelete", "Room amenity cannot be deleted because it is assigned to room types.");

	public static readonly Error NotFound =
		Error.NotFound("RoomAmenity.NotFound", "Room amenity was not found.");
}