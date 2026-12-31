using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Features.Bookings.Dtos
{
	public sealed record BookingDto(
	Guid Id,
	Guid RoomId,
	Guid AppUserId,
	DateTimeOffset BookingDate,
	DateTimeOffset CheckInDate,
	DateTimeOffset CheckOutDate,
	decimal Price);
}
