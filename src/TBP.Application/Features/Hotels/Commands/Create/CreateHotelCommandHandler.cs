using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Hotel;

namespace TBP.Application.Features.Hotels.Commands.Create
{
	public class CreateHotelCommandHandler(
		IAppDbContext context,
		HybridCache cache,
		ILogger<CreateHotelCommandHandler> logger,
		IMapper mapper
		) : IRequestHandler<CreateHotelCommand, Result<HotelDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly HybridCache cache = cache;
		private readonly ILogger<CreateHotelCommandHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<HotelDto>> Handle(CreateHotelCommand request, CancellationToken cancellationToken)
		{
			

			var result = Hotel.Create(
				Guid.NewGuid(),
				request.CityId,
				request.OwnerId,
				request.Name,
				request.Rating,
				request.StreetAddress,
				request.Description,
				request.PhoneNumber,
				request.FloorsNumber
				);

			if (result.IsError)
			{
				return result.Errors;
			}
			context.Hotels.Add(result.Value);
			await context.SaveChangesAsync(cancellationToken);
			await cache.RemoveByTagAsync("hotel", cancellationToken);
			logger.LogInformation("Hotel created successfully. Id: {HotelId}", result.Value.Id);
			return mapper.Map<HotelDto>(result.Value);
		}
	}
}
