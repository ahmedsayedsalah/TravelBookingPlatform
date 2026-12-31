using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Application.Features.Discounts.Queries.GetRoomTypeDiscounts;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetAll
{
	public class GetRoomAmentitiesQueryHandler
	(
	IAppDbContext context,
	IMapper mapper
	) : IRequestHandler<GetRoomAmentitiesQuery, Result<List<RoomAmentitiesDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly IMapper mapper = mapper;

		public async Task<Result<List<RoomAmentitiesDto>>> Handle(GetRoomAmentitiesQuery request, CancellationToken cancellationToken)
		{
			var roomAmentity = await context.RoomAmentities.AsNoTracking().ToListAsync();

			return mapper.Map<List<RoomAmentitiesDto>>(roomAmentity);
		}
	}
}
