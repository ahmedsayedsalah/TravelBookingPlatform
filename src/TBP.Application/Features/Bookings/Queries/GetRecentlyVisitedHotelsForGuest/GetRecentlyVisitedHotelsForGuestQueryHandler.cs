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
using TBP.Application.Features.Hotels.Dtos;
using TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetById;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Bookings.Queries.GetRecentlyVisitedHotelsForGuest
{
	public sealed class GetRecentlyVisitedHotelsForGuestQueryHandler
		(
		IAppDbContext context,
	    ILogger<GetRoomAmentityByIdQueryHandler> logger,
	    IMapper mapper
		) : IRequestHandler<GetRecentlyVisitedHotelsForGuestQuery, Result<List<HotelDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<GetRoomAmentityByIdQueryHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<List<HotelDto>>> Handle(GetRecentlyVisitedHotelsForGuestQuery request, CancellationToken cancellationToken)
		{
			var visitedHotels =await (from booking in context.Bookings
								 join room in context.Rooms on booking.RoomId equals room.Id
								 join roomType in context.RoomTypes on room.RoomTypeId equals roomType.Id
								 join hotel in context.Hotels on roomType.HotelId equals hotel.Id
								 where booking.AppUserId == request.guestId
								 orderby booking.CheckInDate descending
								 select hotel).Distinct().Take(request.Count).ToListAsync();


			return mapper.Map<List<HotelDto>>(visitedHotels);
		}
	}
}
