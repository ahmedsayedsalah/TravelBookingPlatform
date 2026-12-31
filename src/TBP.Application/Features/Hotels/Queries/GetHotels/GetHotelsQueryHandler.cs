using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Application.Common.Models;
using TBP.Application.Features.Cities.Dtos;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Queries.GetHotels
{
	public class GetHotelsQueryHandler(
		IAppDbContext context,
		IMapper mapper
		) : IRequestHandler<GetHotelsQuery, Result<PaginatedList<HotelDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly IMapper mapper = mapper;

		public async Task<Result<PaginatedList<HotelDto>>> Handle(GetHotelsQuery request, CancellationToken cancellationToken)
		{
			var hotelQuery = context.Hotels.AsNoTracking().AsQueryable();

			var search = request?.Search?.Trim().ToLower();
			if (!string.IsNullOrWhiteSpace(search)) // comparison cases
				hotelQuery = hotelQuery.Where(
					c => c.Name.ToLower().Contains(search)
					|| c.Description.ToLower().Contains(search)
					|| c.StreetAddress.ToLower().Contains(search)
					);
			var count = await hotelQuery.CountAsync();
			var items = await hotelQuery.Skip((request.PageNumber - 1) * request.PageSize)
							 .Take(request.PageSize)
							 .AsNoTracking()
							 .ToListAsync();

			return new PaginatedList<HotelDto>
			{
				PageData = new PageData(request.PageNumber, request.PageSize, count),
				Items = mapper.Map<List<HotelDto>>(items)
			};
		}
	}
}
