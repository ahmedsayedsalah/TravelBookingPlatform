using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Bookings.Dtos;
using TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetById;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Bookings.Queries.GetBookingsForAuthenticatedGuest
{
	public sealed class GetBookingsForAuthenticatedGuestQueryHandler(
	IAppDbContext context,
	ILogger<GetRoomAmentityByIdQueryHandler> logger,
	IMapper mapper) : IRequestHandler<GetBookingsForAuthenticatedGuestQuery, Result<List<BookingDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<GetRoomAmentityByIdQueryHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<List<BookingDto>>> Handle(GetBookingsForAuthenticatedGuestQuery request, CancellationToken cancellationToken)
		{
			var bookings = await (from booking in context.Bookings
								 where booking.AppUserId == request.UserId
								  orderby booking.CheckInDate descending
								 select booking)
				   .Take(request.Count).ToListAsync();

			return mapper.Map<List<BookingDto>>(bookings);
		}
	}
}
