using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Application.Features.Discounts.Queries.GetById;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetById
{
	public class GetRoomAmentityByIdQueryHandler
	(
	IAppDbContext context,
	ILogger<GetRoomAmentityByIdQueryHandler> logger,
	IMapper mapper
	) : IRequestHandler<GetRoomAmentityByIdQuery, Result<RoomAmentitiesDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<GetRoomAmentityByIdQueryHandler> logger = logger;
		private readonly IMapper mapper = mapper;


		async Task<Result<RoomAmentitiesDto>> IRequestHandler<GetRoomAmentityByIdQuery, Result<RoomAmentitiesDto>>.Handle(GetRoomAmentityByIdQuery request, CancellationToken cancellationToken)
		{
			var roomAmentity = await context.RoomAmentities.FirstOrDefaultAsync(c => c.Id == request.Id);

			if (roomAmentity is null)
			{
				logger.LogWarning(
				"Room amenity with Id '{AmenityId}' was not found.",
				request.Id);

				return RoomAmenitiesErrors.NotFound;
			}
			return mapper.Map<RoomAmentitiesDto>(roomAmentity);
		}
	}
}
