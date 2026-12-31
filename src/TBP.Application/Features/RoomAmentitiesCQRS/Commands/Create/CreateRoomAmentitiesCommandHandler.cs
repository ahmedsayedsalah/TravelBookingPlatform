using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Create
{
	public class CreateRoomAmentitiesCommandHandler
(
IAppDbContext context,
ILogger<CreateRoomAmentitiesCommandHandler> logger,
HybridCache cach,
IMapper mapper
) : IRequestHandler<CreateRoomAmentitiesCommand, Result<RoomAmentitiesDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<CreateRoomAmentitiesCommandHandler> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<RoomAmentitiesDto>> Handle(CreateRoomAmentitiesCommand request, CancellationToken ct)
		{
			var result = RoomAmentities.Create(Guid.NewGuid()
				, request.Name,request.Description);

			if (result.IsError)
			{
				return result.Errors;
			}
			context.RoomAmentities.Add(result.Value);
			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("RoomAmentity", ct);
			logger.LogInformation("Room amenity created successfully. Id: {AmenityId}", result.Value.Id);
			return mapper.Map<RoomAmentitiesDto>(result.Value);
		}
	}
}
