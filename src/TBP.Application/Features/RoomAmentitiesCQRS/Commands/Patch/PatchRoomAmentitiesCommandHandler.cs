using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.RoomAmentitiesCQRS.Commands.Patch;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Patch
{
	public class PatchRoomAmentitiesCommandHandler
(
IAppDbContext context,
ILogger<PatchRoomAmentitiesCommandHandler> logger,
HybridCache cach,
IMapper mapper
) : IRequestHandler<PatchRoomAmentitiesCommand, Result<Updated>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<PatchRoomAmentitiesCommandHandler> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<Updated>> Handle(PatchRoomAmentitiesCommand request, CancellationToken ct)
		{
			var existing = await context.RoomAmentities
				.FirstOrDefaultAsync(c => c.Id == request.Id);

			if (existing is null)
			{
				logger.LogWarning(
				"Room amenity patch aborted. Amenity with Id '{AmenityId}' was not found.",
				request.Id);

				return RoomAmenitiesErrors.NotFound;
			}

			var result = existing.Patch(request.Name,request.Description);

			if(result.IsError)
				return result.Errors;

			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("RoomAmentity", ct);
			logger.LogInformation("Room amenity patched successfully. Id: {AmenityId}", request.Id);
			return Result.Updated;
		}
	}
}
