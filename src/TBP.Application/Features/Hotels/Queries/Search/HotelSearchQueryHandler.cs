using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Common.Models;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.City;
using TBP.Domain.Entities.Discounts;
using TBP.Domain.Entities.Hotel;
using TBP.Infrastructure.Utils;

namespace TBP.Application.Features.Hotels.Queries.Search
{
	public sealed class HotelSearchQueryHandler(
		IAppDbContext context,
		HybridCache cach
		):IRequestHandler<HotelSearchQuery,Result<PaginatedList<HotelSearchResult>>>
	{
		private readonly IAppDbContext context = context;
		private readonly HybridCache cach = cach;

		public async Task<Result<PaginatedList<HotelSearchResult>>> Handle(HotelSearchQuery request, CancellationToken cancellationToken)
		{
			/*
			  Response: 
			  city:
			  Guid CityId ,
	          string CityName ,
			  
			  hotel:
	          Guid HotelId ,
	          string HotelName,

			  room:
	          float Rating ,
	          Guid RoomId ,

			  roomType:
	          string RoomType ,
	          float RoomPricePerNight , 
	          float Discount
			 */

			// query of city
			var cityFilterQuery = context.Cities.AsQueryable();
			if (request.CityName is not null)
				cityFilterQuery=cityFilterQuery.Where(c => c.Name.ToLower() 
				.Contains(request.CityName.Trim().ToLower()));

			// query of room
			var roomFilterQuery = from room in context.Rooms
								  where room.AdultsCapacity == request.AdultsCapacity &&
										room.ChildernCapacity == request.ChildernCapacity &&
										context.Bookings.Where(booking => booking.RoomId == room.Id).All
										(booking => request.CheckInDate.Date > booking.CheckOutDate.Date ||
										request.CheckOutDate.Date < booking.CheckInDate.Date)
								  select room;
			//		var roomFilterQuery =
			//from room in context.Rooms
			//where room.AdultsCapacity == request.AdultsCapacity &&
			//	  room.ChildernCapacity == request.ChildernCapacity &&
			//	  !context.Bookings.Any(booking =>
			//		  booking.RoomId == room.Id &&
			//		  booking.CheckInDate < request.CheckOutDate &&
			//		  booking.CheckOutDate > request.CheckInDate)
			//select room;

			// query of hotel
			var hotelFilterQuery = from hotel in context.Hotels
								   where hotel.Rating >= request.StarRate
								   select hotel;

			
			// full query
			var query = from city in cityFilterQuery
						join hotel in hotelFilterQuery on city.Id equals hotel.CityId
						join roomType in context.RoomTypes on hotel.Id equals roomType.HotelId
						join room in roomFilterQuery on roomType.Id equals room.RoomTypeId
						select new HotelSearchResult(
							city.Id,
							city.Name,
							hotel.Id,
							hotel.Name,
							hotel.Rating,
							room.Id,
							roomType.Category.ToString(),
							roomType.PricePerNight,
							DiscountUtils.GetActiveDiscount(roomType.Discounts)
							);

			var count = await query.CountAsync();
			var items=await query.Skip((request.PageNumber-1)*request.PageSize)
				             .Take(request.PageSize)
							 .AsNoTracking()
							 .ToListAsync();

			return new PaginatedList<HotelSearchResult>
			{
				PageData = new PageData(request.PageNumber, request.PageSize, count),
				Items = items
			};
		}
	}
}
