using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Cities.Queries.GetTrending
{
	public sealed class GetTrendingCitiesQueryHandler(
		IAppDbContext context,
		IMapper mapper
		) : IRequestHandler<GetTrendingCitiesQuery, Result<List<CityDto>>>
	{
		private readonly IMapper mapper = mapper;

		public async Task<Result<List<CityDto>>> Handle(GetTrendingCitiesQuery request, CancellationToken cancellationToken)
		{
			var trendingIds =await (from booking in context.Bookings
							   join room in context.Rooms on booking.RoomId equals room.Id
							   join roomType in context.RoomTypes on room.RoomTypeId equals roomType.Id
							   join hotel in context.Hotels on roomType.HotelId equals hotel.Id
							   join city in context.Cities on hotel.CityId equals city.Id
							   group city by city.Id into groupCities
							   orderby groupCities.Count() descending
							   select groupCities.Key)
							   .Take(5)
			                   .ToListAsync();
			var trendingCities = context.Cities.Where(
				c => trendingIds.Contains(c.Id));

			return mapper.Map<List<CityDto>>( trendingCities.OrderBy(c=> trendingIds.IndexOf(c.Id)).ToList());
		}
	}
}
