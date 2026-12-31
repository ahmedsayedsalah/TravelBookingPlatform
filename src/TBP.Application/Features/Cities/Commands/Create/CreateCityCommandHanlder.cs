using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.City;

namespace TBP.Application.Features.Cities.Commands.Create
{
	public class CreateCityCommandHanlder
		(
		IAppDbContext context,
		ILogger<CreateCityCommandHanlder> logger,
		HybridCache cach,
		IMapper mapper
		) : IRequestHandler<CreateCityCommand, Result<CityDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<CreateCityCommandHanlder> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<CityDto>> Handle(CreateCityCommand request, CancellationToken ct)
		{
			var exixtedCity = await context.Cities.FirstOrDefaultAsync(
				c => EF.Functions.Like(c.Name, request.Name), ct);
			if(exixtedCity is null)
			{
				logger.LogWarning("Duplicate city name '{CityName}'", request.Name);
				return CityErrors.CityExists;
			}
			var result = City.Create(Guid.NewGuid(),
				request.Name, request.CountryName, request.CountryCode
				, request.PostCode);

			if (result.IsError)
			{
				return result.Errors;
			}
			context.Cities.Add(result.Value);
			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("city", ct);
			logger.LogInformation("City created successfully. Id: {CityId}", result.Value.Id);
			return mapper.Map<CityDto>(result.Value);
		}
	}
}
