using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Common.Models;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Queries.Search
{
	public sealed record HotelSearchQuery
	(
		DateTimeOffset CheckInDate,
		DateTimeOffset CheckOutDate,
		double StarRate=3,
		int AdultsCapacity=1,
		int ChildernCapacity=2,
		string? CityName=null,
		int PageNumber=1,
		int PageSize=5
		) : ICachedQuery<Result<PaginatedList<HotelSearchResult>>>
	{

		public string[] Tags => ["hotel"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
		public string CacheKey =>
	$"hotels:search:" +
	$"{CheckInDate.UtcDateTime:yyyyMMddHHmm}_" +
	$"{CheckOutDate.UtcDateTime:yyyyMMddHHmm}_" +
	$"{StarRate:0.##}_" +
	$"{AdultsCapacity}_" +
	$"{ChildernCapacity}_" +
	$"{CityName?.Trim().ToLowerInvariant() ?? "all"}_" +
	$"p{PageNumber}_s{PageSize}";
	}
}
