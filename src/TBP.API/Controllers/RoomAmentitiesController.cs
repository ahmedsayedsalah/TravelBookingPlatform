using MediatR;
using Microsoft.AspNetCore.Mvc;
using TBP.Application.Features.RoomAmentitiesCQRS.Commands.Create;
using TBP.Application.Features.RoomAmentitiesCQRS.Commands.Delete;
using TBP.Application.Features.RoomAmentitiesCQRS.Commands.Patch;
using TBP.Application.Features.RoomAmentitiesCQRS.Commands.Update;
using TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetAll;
using TBP.Application.Features.RoomAmentitiesCQRS.Queries.GetById;
namespace TBP.API.Controllers
{
	[Route("api/room-amenities")]
	public class RoomAmentitiesController(ISender sender) : ApiController
	{
		private readonly ISender sender = sender;

		[HttpGet]
		public async Task<IActionResult> GetRoomAmentities(CancellationToken ct)
		{
			var result = await sender.Send(new GetRoomAmentitiesQuery(), ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetRoomAmentitiesById(Guid id, CancellationToken ct)
		{
			var result = await sender.Send(new GetRoomAmentityByIdQuery(id), ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
		[HttpPost]
		public async Task<IActionResult> CreateAmentities(CreateRoomAmentitiesCommand command, CancellationToken ct)
		{
			var result = await sender.Send(command, ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}

		[HttpPut]
		public async Task<IActionResult> UpdateRoomAmentities(UpdateRoomAmentitiesCommand command, CancellationToken ct)
		{
			var result = await sender.Send(command, ct);

			return result.Match(
			   resp => NoContent(), Problem);
		}
		[HttpPatch]
		public async Task<IActionResult> PatchRoomAmentities(PatchRoomAmentitiesCommand command, CancellationToken ct)
		{
			var result = await sender.Send(command, ct);

			return result.Match(
			   resp => NoContent(), Problem);
		}
		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> DeleteRoomAmentity(Guid id, CancellationToken ct)
		{
			var result = await sender.Send(new DeleteRoomAmentitiesCommand(id), ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
	}
}
