using TBP.Application.Common.Interfaces;
using TBP.Application.Common.Models;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Queries.GetHotels
{
	public sealed record GetHotelsQuery(
			int PageNumber = 1,
            int PageSize = 10,
            string? Search = null
		) : ICachedQuery<Result<PaginatedList<HotelDto>>>
	{
		public string CacheKey =>
$"hotels:page:{PageNumber}:size:{PageSize}:search:{Search?.Trim().ToLowerInvariant()}";


		public string[] Tags => ["hotel"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
