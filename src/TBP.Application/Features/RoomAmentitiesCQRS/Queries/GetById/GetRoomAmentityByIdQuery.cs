using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetById
{
	public sealed record GetRoomAmentityByIdQuery
(
Guid Id
) : ICachedQuery<Result<RoomAmentitiesDto>>
	{
		public string CacheKey => $"roomAmentity_{Id}";

		public string[] Tags => ["RoomAmentity"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
