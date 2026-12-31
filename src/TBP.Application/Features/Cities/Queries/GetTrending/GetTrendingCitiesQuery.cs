using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Cities.Queries.GetTrending
{
	public sealed record GetTrendingCitiesQuery : ICachedQuery<Result<List<CityDto>>>
	{
		public string CacheKey => "cities";

		public string[] Tags => ["city"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
