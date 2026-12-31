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
using TBP.Application.Features.Bookings.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.Discounts;
using TBP.Infrastructure.Utils;

namespace TBP.Application.Features.Bookings.Commands.Reserve
{
	public sealed class ReserveBookingCommandHandler
	(
		IAppDbContext context,
		HybridCache cache,
		ILogger<ReserveBookingCommandHandler> logger,
		IMapper mapper
		) : IRequestHandler<ReserveBookingCommand, Result<BookingDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly HybridCache cache = cache;
		private readonly ILogger<ReserveBookingCommandHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<BookingDto>> Handle(ReserveBookingCommand request, CancellationToken cancellationToken)
		{

			var price =await (from room in context.Rooms
						where room.Id == request.RoomId
						join roomType in context.RoomTypes
						on room.RoomTypeId equals roomType.Id
						select roomType.PricePerNight *(1- 
						DiscountUtils.GetActiveDiscount(roomType.Discounts)))
						.SingleAsync();

			if (request.CheckOutDate <= request.CheckInDate)
			{
				logger.LogWarning(
					"Booking aborted. Invalid date range for Room '{RoomId}': {CheckInDate} - {CheckOutDate}.",
					request.RoomId,
					request.CheckInDate,
					request.CheckOutDate);

				return BookingErrors.InvalidDateRange;
			}

			var hasOverlap = await context.Bookings.AnyAsync(
			b => b.RoomId == request.RoomId
				 && b.CheckInDate < request.CheckOutDate
				 && b.CheckOutDate > request.CheckInDate,
			cancellationToken);

			if (hasOverlap)
			{
				logger.LogWarning(
					"Booking aborted. Room '{RoomId}' is already booked between {CheckInDate} and {CheckOutDate}.",
					request.RoomId,
					request.CheckInDate,
					request.CheckOutDate);

				return BookingErrors.OverlappingBooking; 
			}
			var bookingResult = Booking.Create(Guid.NewGuid()
				, request.RoomId,
				new Guid("72075631-53b7-483e-88f1-aba7797ae00a") // todo: update later
				, request.BookingDate, request.CheckInDate
				, request.CheckOutDate, price);

			var booking = bookingResult.Value;
			context.Bookings.Add(booking);
			await context.SaveChangesAsync(cancellationToken);
			await cache.RemoveByTagAsync("booking", cancellationToken);
			logger.LogInformation(
			"Booking reserved successfully. Id: {BookingId}, RoomId: {RoomId}, TotalPrice: {TotalPrice}",
			booking.Id,
			booking.RoomId,
			booking.Price);
			return mapper.Map<BookingDto>(booking);
		}
	}
}
