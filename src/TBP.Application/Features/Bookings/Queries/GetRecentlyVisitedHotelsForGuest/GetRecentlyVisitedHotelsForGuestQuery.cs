using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Bookings.Queries.GetRecentlyVisitedHotelsForGuest
{
	public record GetRecentlyVisitedHotelsForGuestQuery(Guid guestId,int Count=5)
		: ICachedQuery<Result<List<HotelDto>>>
	{
		public string CacheKey => $"HotelForGuest_{guestId}";

		public string[] Tags => ["booking"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}
