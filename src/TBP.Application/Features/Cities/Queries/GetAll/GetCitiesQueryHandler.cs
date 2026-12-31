using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TBP.Application.Common.Interfaces;
using TBP.Application.Common.Models;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Cities.Queries.GetAll
{
	public class GetCitiesQueryHandler(
		IAppDbContext context,
		IMapper mapper
		) : IRequestHandler<GetCitiesQuery, Result<PaginatedList<CityDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly IMapper mapper = mapper;

		public async Task<Result<PaginatedList<CityDto>>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
		{
			var cityQuery = context.Cities.AsQueryable();

			var search = request?.Search?.Trim().ToLower();
			if (!string.IsNullOrWhiteSpace(search)) // comparison cases
				cityQuery = cityQuery.Where(
					c => c.Name.ToLower().Contains(search)
					|| c.CountryName.ToLower().Contains(search)
					);

			if (request!.IncludeHotels)
				cityQuery = cityQuery.Include(c => c.Hotels);

			var count=await cityQuery.CountAsync();
			var items= await cityQuery.Skip((request.PageNumber - 1) * request.PageSize)
							 .Take(request.PageSize)
							 .AsNoTracking()
							 .ToListAsync();

			return new PaginatedList<CityDto>
			{
				PageData= new PageData(request.PageNumber,request.PageSize,count),
				Items = mapper.Map<List<CityDto>>(items)
			};
		}
	}
}
