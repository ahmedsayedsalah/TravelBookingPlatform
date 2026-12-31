using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Discounts;

public static class DiscountErrors
{
	public static readonly Error RoomTypeRequired =
		Error.Validation("Discount.RoomTypeRequired", "Room type is required.");

	public static readonly Error InvalidDiscountPercentage =
		Error.Validation("Discount.InvalidDiscountPercentage", "Discount percentage must be greater than 0 and less than or equal to 1.");

	public static readonly Error InvalidDateRange =
		Error.Validation("Discount.InvalidDateRange", "End date must be later than the start date.");

	public static readonly Error OverlappingDiscount =
		Error.Conflict("Discount.Overlapping", "A discount already exists for this room type during the specified period.");

	public static readonly Error NotFound =
		Error.NotFound("Discount.NotFound", "Discount was not found.");
}