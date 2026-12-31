using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Queries.HotelAvailableRooms
{
	public sealed record GetHotelAvailableRoomsQuery
		(
		Guid hotelId,
		DateTimeOffset CheckInDate,
		DateTimeOffset CheckOutDate
		) : ICachedQuery<Result<List<RoomDto>>>
	{
		public string CacheKey => $"hotels:hotelId:${hotelId}:CheckInDate:${CheckInDate}:CheckOutDate:${CheckOutDate}";

		public string[] Tags => ["Hotel"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
