using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Bookings.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Bookings.Queries.GetBookingsForAuthenticatedGuest
{
	public sealed record GetBookingsForAuthenticatedGuestQuery(
	Guid UserId,
	int Count) : ICachedQuery<Result<List<BookingDto>>>
	{
		public string CacheKey => $"BookingForGuest_{UserId}";

		public string[] Tags => ["booking"];

		public TimeSpan Expiration => TimeSpan.FromMinutes(10);
	}
}

