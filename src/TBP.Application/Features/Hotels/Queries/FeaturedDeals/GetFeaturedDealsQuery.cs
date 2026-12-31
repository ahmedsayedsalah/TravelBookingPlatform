using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Common.Models;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Queries.FeaturedDeals
{
	public sealed record GetFeaturedDealsQuery(int Count=5)
		: ICachedQuery<Result<List<FeaturedDealDto>>>
	{
		public string CacheKey => $"featured-detals:count{Count}";

		public string[] Tags => ["hotel"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
