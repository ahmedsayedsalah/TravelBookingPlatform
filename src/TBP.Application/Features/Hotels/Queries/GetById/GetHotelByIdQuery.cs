using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Queries.GetById
{
	public sealed record GetHotelByIdQuery(Guid Id) : ICachedQuery<Result<HotelDto>>
	{
		public string CacheKey => $"hotel_{Id}";

		public string[] Tags => ["hotel"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
