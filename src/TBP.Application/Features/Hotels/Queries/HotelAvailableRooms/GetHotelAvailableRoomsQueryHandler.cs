using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Discounts;

namespace TBP.Application.Features.Hotels.Queries.HotelAvailableRooms
{
	public sealed class GetHotelAvailableRoomsQueryHandler
		(
		IAppDbContext context,
		IMapper mapper
		) : IRequestHandler<GetHotelAvailableRoomsQuery, Result<List<RoomDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly IMapper mapper = mapper;

		public async Task<Result<List<RoomDto>>> Handle(GetHotelAvailableRoomsQuery request, CancellationToken cancellationToken)
		{
			var query = await(
				from roomType in context.RoomTypes
				join room in context.Rooms on roomType.Id equals room.RoomTypeId
				where roomType.HotelId == request.hotelId
				&& !context.Bookings.Any(booking =>
				booking.RoomId == room.Id
				&& (request.CheckOutDate > booking.CheckInDate
				&& request.CheckInDate < booking.CheckOutDate))
				select room
				).ToListAsync(cancellationToken);

			return mapper.Map<List<RoomDto>>(query);
		}
	}
}
