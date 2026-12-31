using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Discounts
{
	public sealed class Discount : AuditableEntity
	{
		public Guid RoomTypeId { get; private set; }
		public decimal DiscountPercentage { get; private set; }
		public DateTimeOffset FromDate { get; private set; }
		public DateTimeOffset EndDate { get; private set; }
		private Discount()
		{

		}

		private Discount(Guid id, Guid roomTypeId, decimal discountPercentage
			, DateTimeOffset fromDate, DateTimeOffset endDate) : base(id)
		{
			RoomTypeId = roomTypeId;
			DiscountPercentage = discountPercentage;
			FromDate = fromDate;
			EndDate = endDate;
		}

		public static Result<Discount> Create(Guid id, Guid roomTypeId, decimal discountPercentage
			, DateTimeOffset fromDate, DateTimeOffset endDate)
		{
			if (roomTypeId == Guid.Empty)
			{
				return DiscountErrors.RoomTypeRequired;
			}

			if (discountPercentage <= 0 || discountPercentage > 1)
			{
				return DiscountErrors.InvalidDiscountPercentage;
			}

			if (endDate <= fromDate)
			{
				return DiscountErrors.InvalidDateRange;
			}
			return new Discount(id, roomTypeId, discountPercentage, fromDate, endDate);
		}
		public Result<Updated> Update(Guid roomTypeId, decimal discountPercentage
			, DateTimeOffset fromDate, DateTimeOffset endDate)
		{
			if (roomTypeId == Guid.Empty)
			{
				return DiscountErrors.RoomTypeRequired;
			}

			if (discountPercentage <= 0 || discountPercentage > 1)
			{
				return DiscountErrors.InvalidDiscountPercentage;
			}

			if (endDate <= fromDate)
			{
				return DiscountErrors.InvalidDateRange;
			}
			RoomTypeId = roomTypeId;
			DiscountPercentage = discountPercentage;
			FromDate = fromDate;
			EndDate = endDate;
			return Result.Updated;
		}
	}
}
