using TBP.Domain.Common;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Discounts.Enums;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Domain.Entities.Discounts
{
	public sealed class RoomType : AuditableEntity
	{
		public Guid HotelId { get; private set; }
		public RoomCategory Category { get; private set; }
		public decimal PricePerNight { get; private set; }
		private readonly List<Discount> _discounts = new();
		public IEnumerable<Discount> Discounts => _discounts.AsReadOnly();

		private readonly List<RoomAmentities> _roomAmentities = new();
		public IEnumerable<RoomAmentities> RoomAmentities => _roomAmentities.AsReadOnly();

		private RoomType()
		{

		}

		private RoomType(Guid id, Guid hotelId, RoomCategory category
			, decimal pricePerNight) : base(id)
		{
			HotelId = hotelId;
			Category = category;
			PricePerNight = pricePerNight;
		}
		public static Result<RoomType> Create(Guid id, Guid hotelId, RoomCategory category
			, decimal pricePerNight)
		{
			if (hotelId == Guid.Empty)
			{
				return RoomTypeErrors.HotelRequired;
			}

			if (!Enum.IsDefined(category))
			{
				return RoomTypeErrors.InvalidCategory;
			}

			if (pricePerNight <= 0)
			{
				return RoomTypeErrors.InvalidPricePerNight;
			}
			return new RoomType(id, hotelId, category, pricePerNight);
		}
		public Result<Updated> Update(Guid hotelId, RoomCategory category
			, decimal pricePerNight)
		{
			if (hotelId == Guid.Empty)
			{
				return RoomTypeErrors.HotelRequired;
			}

			if (!Enum.IsDefined(category))
			{
				return RoomTypeErrors.InvalidCategory;
			}

			if (pricePerNight <= 0)
			{
				return RoomTypeErrors.InvalidPricePerNight;
			}
			HotelId = hotelId;
			Category = category;
			PricePerNight = pricePerNight;
			return Result.Updated;
		}
	}
}
