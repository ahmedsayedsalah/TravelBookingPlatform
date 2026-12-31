using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Hotel;

namespace TBP.Application.Features.Hotels.Commands.Update
{
	public class UpdateHotelCommandHandler(
	IAppDbContext context,
	HybridCache cache,
	ILogger<UpdateHotelCommandHandler> logger,
	IMapper mapper
	) : IRequestHandler<UpdateHotelCommand, Result<Updated>>
	{
		private readonly IAppDbContext context = context;
		private readonly HybridCache cache = cache;
		private readonly ILogger<UpdateHotelCommandHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<Updated>> Handle(UpdateHotelCommand request, CancellationToken cancellationToken)
		{
			var existing = await context.Hotels.
				FirstOrDefaultAsync(h => h.Id == request.Id);

			if (existing is null)
			{
				logger.LogWarning(
				"Hotel update aborted. Hotel with Id '{HotelId}' was not found.",
				request.Id);

				return HotelErrors.NotFound;
			}

			var result= existing!.Update(
				request.CityId,
				request.OwnerId,
				request.Name,
				request.Rating,
				request.StreetAddress,
				request.PhoneNumber,
				request.Description,
				request.FloorsNumber
				);

			if (result.IsError)
			{
				return result.Errors;
			}
			await context.SaveChangesAsync(cancellationToken);
			await cache.RemoveByTagAsync("hotel", cancellationToken);
			logger.LogInformation("Hotel updated successfully. Id: {HotelId}", request.Id);
			return Result.Updated;
		}
	}
}
