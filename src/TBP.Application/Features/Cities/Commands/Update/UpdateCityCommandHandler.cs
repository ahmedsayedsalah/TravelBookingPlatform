using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.City;

namespace TBP.Application.Features.Cities.Commands.Update
{
	public class UpdateCityCommandHandler
		(
		IAppDbContext context,
		ILogger<UpdateCityCommandHandler> logger,
		HybridCache cach,
		IMapper mapper
		) : IRequestHandler<UpdateCityCommand, Result<Updated>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<UpdateCityCommandHandler> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<Updated>> Handle(UpdateCityCommand request, CancellationToken ct)
		{
			var existing = await context.Cities
				.FirstOrDefaultAsync(c => c.Id == request.Id);

			if (existing is null)
			{
				logger.LogWarning("City update aborted. City with Id '{CityId}' was not found.", request.Id);

				return CityErrors.NotFound;
			}

			var result = existing.Update(request.Name,
				request.CountryName, request.CountryCode, request.PostCode);

			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("city", ct);
			logger.LogInformation("City updated successfully. Id: {CityId}", existing.Id);
			return Result.Updated;
		}
	}
}
