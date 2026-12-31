using MediatR;
using Microsoft.AspNetCore.Mvc;
using TBP.Application.Features.Hotels.Commands.Create;
using TBP.Application.Features.Hotels.Commands.Update;
using TBP.Application.Features.Hotels.Queries.GetById;
using TBP.Application.Features.Hotels.Queries.GetHotels;
using TBP.Application.Features.Hotels.Queries.HotelAvailableRooms;

namespace TBP.API.Controllers
{
	[Route("/api/hotels")]
	public class HotelsController(ISender sender) : ApiController
	{
		private readonly ISender sender = sender;

		[HttpGet]
		public async Task<IActionResult> GetHotels([FromQuery] GetHotelsQuery query, CancellationToken ct)
		{
			var result = await sender.Send(query, ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetHotelById(Guid id, CancellationToken ct)
		{
			var result = await sender.Send(new GetHotelByIdQuery(id), ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
		[HttpPost]
		public async Task<IActionResult> CreateHotel(CreateHotelCommand command, CancellationToken ct)
		{
			var result = await sender.Send(command, ct);

			return result.Match(
			   resp => CreatedAtRoute(new {id=resp.Id},resp), Problem);
		}

		[HttpPut]
		public async Task<IActionResult> UpdateHotel(UpdateHotelCommand command, CancellationToken ct)
		{
			var result = await sender.Send(command, ct);

			return result.Match(
			   resp => NoContent(), Problem);
		}
		[HttpGet("{hotelId:guid}/available-rooms")]
		public async Task<IActionResult> GetHotelAvailableRooms([FromRoute] Guid hotelId,
	[FromQuery] DateTimeOffset checkInDate,
	[FromQuery] DateTimeOffset checkOutDate,CancellationToken ct)
		{
			var result = await sender.Send(new GetHotelAvailableRoomsQuery(hotelId,checkInDate,checkOutDate), ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
	}
}
