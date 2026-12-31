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
using TBP.Domain.Entities.City;
using TBP.Infrastructure.Utils;

namespace TBP.Application.Features.Hotels.Queries.FeaturedDeals
{
	public sealed class GetFeaturedDealsQueryHandler(
		IAppDbContext context
		) : IRequestHandler<GetFeaturedDealsQuery,Result<List<FeaturedDealDto>>>
	{
		private readonly IAppDbContext context = context;

		public async Task<Result<List<FeaturedDealDto>>> Handle(GetFeaturedDealsQuery request, CancellationToken cancellationToken)
		=> (await(from city in context.Cities
						 join hotel in context.Hotels on city.Id equals hotel.CityId
						 join roomType in context.RoomTypes on hotel.Id equals roomType.HotelId
						 let activeDiscount = DiscountUtils.GetActiveDiscount(roomType.Discounts)
						 select new FeaturedDealDto(
							 city.Name,
							 hotel.Id,
							 hotel.Name,
							 hotel.Rating,
							 roomType.Id,
							 roomType.PricePerNight,
							 activeDiscount,
							 (1 - activeDiscount) * roomType.PricePerNight
							 )).ToListAsync())
							 .OrderByDescending(r=> r.Discount)
							 .ThenBy(r=> r.FinalRoomPrice).Take(request.Count)
							 .ToList();

		}
}
