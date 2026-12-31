using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TBP.Application.Features.Bookings.Commands.Cancel;
using TBP.Application.Features.Bookings.Commands.Reserve;
using TBP.Application.Features.Bookings.Queries.GetBookingsForAuthenticatedGuest;
using TBP.Application.Features.Bookings.Queries.GetRecentlyVisitedHotelsForGuest;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TBP.API.Controllers
{
	[Route("api/guests")]
	public class GuestsController(ISender sender):ApiController
	{
		private readonly ISender sender = sender;

		// For Admins: Have Premissions to access visited hotels for any user
		[HttpGet("{guestId:guid}/recently-visited-hotels")]
		public async Task<IActionResult> GetRecentlyVisitedHotelsForAuthenticatedGuestAsync(Guid guestId)
		{
			var query = new GetRecentlyVisitedHotelsForGuestQuery(
				guestId);

			var result = await sender.Send(query);

			return result.Match(resp =>
			Ok(resp), Problem);
		}
		// for user himeself
		[HttpGet("recently-visited-hotels")]
		public async Task<IActionResult> GetRecentlyVisitedHotelsForAuthenticatedGuestAsync()
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var query = new GetRecentlyVisitedHotelsForGuestQuery(
				new Guid("72075631-53b7-483e-88f1-aba7797ae00a"));

			var result = await sender.Send(query);

			return result.Match(resp =>
			Ok(resp), Problem);
		}
		[HttpGet("bookings")]
		public async Task<IActionResult> GetBookingsForAuthenticatedGuestAsync(int count= 5)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var query = new GetBookingsForAuthenticatedGuestQuery(
				new Guid("72075631-53b7-483e-88f1-aba7797ae00a")
				, count);

			var result = await sender.Send(query);

			return result.Match(resp =>
			Ok(resp), Problem);
		}
		[HttpPost("bookings")]
		public async Task<IActionResult> ReserveRoomForAuthenticatedGuestAsync(ReserveBookingCommand command)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			//command.UserId=userId;
			var result = await sender.Send(command);

			return result.Match(resp =>
			Ok(resp), Problem);
		}
		[HttpDelete("bookings/{bookingId:guid}")]
		public async Task<IActionResult> CancelBookingForAuthenticatedGuestAsync(Guid bookingId)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			//command.UserId=userId;
			var command = new CancelBookingForAuthenticatedGuestCommand(
				new Guid("6709bd9b-28d9-4892-ab38-d483cc863503"),bookingId);
			var result = await sender.Send(command);

			return result.Match(resp =>
			Ok(resp), Problem);
		}
		//[HttpGet("bookings/{bookingId:guid}/invoices")]
		//public Task<IActionResult> GetInvoiceForAuthenticatedGuest(Guid bookingId)
		//{

		//}
	}
}
