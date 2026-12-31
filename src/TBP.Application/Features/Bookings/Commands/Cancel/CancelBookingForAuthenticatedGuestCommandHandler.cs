using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Bookings.Commands.Reserve;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Bookings;

namespace TBP.Application.Features.Bookings.Commands.Cancel
{
	public sealed class CancelBookingForAuthenticatedGuestCommandHandler
		(
		IAppDbContext context,
		HybridCache cache,
		ILogger<ReserveBookingCommandHandler> logger
		) : IRequestHandler<CancelBookingForAuthenticatedGuestCommand, Result<Deleted>>
	{
		private readonly IAppDbContext context = context;
		private readonly HybridCache cache = cache;
		private readonly ILogger<ReserveBookingCommandHandler> logger = logger;

		public async Task<Result<Deleted>> Handle(CancelBookingForAuthenticatedGuestCommand request, CancellationToken cancellationToken)
		{
			var booking = await context.Bookings.FirstOrDefaultAsync
				(b => b.Id == request.BookingId);
			if (booking is null)
			{
				logger.LogWarning(
				"Booking cancellation aborted. Booking '{BookingId}' was not found.",
				request.BookingId);

				return BookingErrors.NotFound;
			}
			if (booking.AppUserId != request.UserId)
			{
				logger.LogWarning(
				"Booking cancellation forbidden. User '{UserId}' attempted to cancel Booking '{BookingId}' owned by '{OwnerId}'.",
				request.UserId,
				request.BookingId,
				booking.AppUserId);

				return Error.Forbidden(
		          "Booking.Forbidden",
		          "You are not allowed to cancel this booking.");
			}
			context.Bookings.Remove(booking!);
			await context.SaveChangesAsync(cancellationToken);
			logger.LogInformation(
			"Booking cancelled successfully. Id: {BookingId}, UserId: {UserId}",
			booking.Id,
			request.UserId);
			await cache.RemoveByTagAsync("booking", cancellationToken);
			return Result.Deleted;
		}
	}
}
