using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Dtos;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Discounts.Queries.GetById
{
	public sealed record GetDiscountByIdQuery
	(
	Guid Id
	) : ICachedQuery<Result<DiscountDto>>
	{
		public string CacheKey => $"discount_{Id}";

		public string[] Tags => ["discount"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
