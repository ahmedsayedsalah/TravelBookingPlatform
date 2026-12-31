using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Features.Bookings.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Bookings.Commands.Reserve
{
	public sealed record ReserveBookingCommand
	(
	Guid RoomId ,
	Guid UserId = default ,
	DateTimeOffset BookingDate = default,
	DateTimeOffset CheckInDate = default,
	DateTimeOffset CheckOutDate = default
		) :IRequest<Result<BookingDto>>;
}
