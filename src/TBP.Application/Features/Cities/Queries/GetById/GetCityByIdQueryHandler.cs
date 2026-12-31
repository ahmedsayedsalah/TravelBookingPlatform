using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.City;

namespace TBP.Application.Features.Cities.Queries.GetById
{
	public class GetCityByIdQueryHandler
		(
		IAppDbContext context,
		ILogger<GetCityByIdQueryHandler> logger,
		IMapper mapper
		) : IRequestHandler<GetCityByIdQuery, Result<CityDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<GetCityByIdQueryHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<CityDto>> Handle(GetCityByIdQuery request, CancellationToken cancellationToken)
		{
			var cityQuery = context.Cities.AsNoTracking().AsQueryable();

			if (request.IncludeHotels)
				cityQuery = cityQuery.Include(c => c.Hotels);

			var city = await cityQuery.SingleOrDefaultAsync(c => c.Id == request.Id);

			if (city is null)
			{
				logger.LogWarning("City with Id '{CityId}' was not found.", request.Id);

				return CityErrors.NotFound;
			}
			return mapper.Map<CityDto>(city);
		}
	}
}
