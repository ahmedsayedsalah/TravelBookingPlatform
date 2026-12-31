using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetAll
{
	public sealed record GetRoomAmentitiesQuery : ICachedQuery<Result<List<RoomAmentitiesDto>>>
	{
		public string CacheKey => $"roomAmentites";

		public string[] Tags => ["RoomAmentity"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
