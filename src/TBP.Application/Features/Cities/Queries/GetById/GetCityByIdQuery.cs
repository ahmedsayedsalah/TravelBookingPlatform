using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Cities.Queries.GetById
{
	public sealed record GetCityByIdQuery
		(
		Guid Id,
		bool IncludeHotels= false
		) : ICachedQuery<Result<CityDto>>
	{
		public string CacheKey => $"city_{Id}:hotel:{IncludeHotels}";

		public string[] Tags => IncludeHotels? ["city","hotel"]: ["city"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
