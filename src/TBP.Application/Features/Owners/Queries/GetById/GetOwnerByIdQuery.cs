using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Owners.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Owners.Queries.GetById
{
	public sealed record GetOwnerByIdQuery
	(
	Guid Id
	) : ICachedQuery<Result<OwnerDto>>
	{
		public string CacheKey => $"owner_{Id}";

		public string[] Tags => ["owner"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
