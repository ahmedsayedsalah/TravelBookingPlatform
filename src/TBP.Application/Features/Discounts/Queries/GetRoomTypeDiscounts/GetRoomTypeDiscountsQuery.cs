using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Discounts.Queries.GetRoomTypeDiscounts
{
	public record GetRoomTypeDiscountsQuery(Guid RoomTypeId)
		: ICachedQuery<Result<List<DiscountDto>>>
	{
		public string CacheKey => $"RoomType:{RoomTypeId}_discounts";

		public string[] Tags => ["discount"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
