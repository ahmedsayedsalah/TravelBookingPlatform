using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Bookings
{
	public sealed class Booking : AuditableEntity
	{

		public Guid RoomId { get; private set; }
		public Guid AppUserId { get; private set; }
		public DateTimeOffset BookingDate { get; private set; }
		public DateTimeOffset CheckInDate { get; private set; }
		public DateTimeOffset CheckOutDate { get; private set; }
		public decimal Price { get; private set; }

		private Booking()
		{

		}

		public Booking(Guid id, Guid roomId, Guid appUserId, DateTimeOffset bookingDate
			, DateTimeOffset checkInDate, DateTimeOffset checkOutDate
			, decimal price) : base(id)
		{
			RoomId = roomId;
			AppUserId = appUserId;
			BookingDate = bookingDate;
			CheckInDate = checkInDate;
			CheckOutDate = checkOutDate;
			Price = price;
		}

		public static Result<Booking> Create(Guid id, Guid roomId, Guid appUserId, DateTimeOffset bookingDate
			, DateTimeOffset checkInDate, DateTimeOffset checkOutDate
			, decimal price)
		{
			if (roomId == Guid.Empty)
			{
				return BookingErrors.RoomRequired;
			}

			if (appUserId == Guid.Empty)
			{
				return BookingErrors.UserRequired;
			}

			if (price <= 0)
			{
				return BookingErrors.InvalidPrice;
			}

			if (checkInDate < bookingDate)
			{
				return BookingErrors.CheckInBeforeBookingDate;
			}

			if (checkOutDate <= checkInDate)
			{
				return BookingErrors.InvalidDateRange;
			}
			return new Booking(id, roomId, appUserId, bookingDate
				, checkInDate, checkOutDate, price); ;
		}

		public Result<Updated> Update(Guid roomId, Guid appUserId, DateTimeOffset bookingDate
			, DateTimeOffset checkInDate, DateTimeOffset checkOutDate
			, decimal price)
		{
			if (roomId == Guid.Empty)
			{
				return BookingErrors.RoomRequired;
			}

			if (appUserId == Guid.Empty)
			{
				return BookingErrors.UserRequired;
			}

			if (price <= 0)
			{
				return BookingErrors.InvalidPrice;
			}

			if (checkInDate < bookingDate)
			{
				return BookingErrors.CheckInBeforeBookingDate;
			}

			if (checkOutDate <= checkInDate)
			{
				return BookingErrors.InvalidDateRange;
			}
			RoomId = roomId;
			AppUserId = appUserId;
			BookingDate = bookingDate;
			CheckInDate = checkInDate;
			CheckOutDate = checkOutDate;
			Price = price;

			return Result.Updated;
		}
	}
}
