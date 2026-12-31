using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Bookings.Commands.Cancel
{
	public sealed record CancelBookingForAuthenticatedGuestCommand
		(
		Guid UserId,
		Guid BookingId
		):IRequest<Result<Deleted>>;
}
