using TBP.Application.Common.Interfaces;
using TBP.Application.Common.Models;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Cities.Queries.GetAll
{
	public sealed record GetCitiesQuery(
		int PageNumber = 1,
	int PageSize = 10,
	string? Search = null,
	bool IncludeHotels = false
		) : ICachedQuery<Result<PaginatedList<CityDto>>>
	{
		public string CacheKey =>
		$"cities:page:{PageNumber}:size:{PageSize}:search:{Search?.Trim().ToLowerInvariant()}:hotels:{IncludeHotels}";

		public string[] Tags => IncludeHotels ? ["city", "hotel"] : ["city"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
