using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Owners.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Owners.Queries.GetAll
{
	public sealed record GetOwnersQuery : ICachedQuery<Result<List<OwnerDto>>>
	{
		public string CacheKey => "owners";

		public string[] Tags => ["owner"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
