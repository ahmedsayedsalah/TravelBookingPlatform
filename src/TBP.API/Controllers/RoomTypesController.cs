using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TBP.Application.Features.Discounts.Commands.Create;
using TBP.Application.Features.Discounts.Commands.Delete;
using TBP.Application.Features.Discounts.Queries.GetById;
using TBP.Application.Features.Discounts.Queries.GetRoomTypeDiscounts;


namespace TBP.API.Controllers
{
	[Route("api/room-types")]
	[ApiController]
	public class RoomTypesController(ISender sender) : ApiController
	{
		private readonly ISender sender = sender;

		[HttpGet("{roomTypeID:guid}/discounts")]
		public async Task<IActionResult> GetRoomTypeDiscounts(Guid roomTypeID)
		{
			var result = await sender.
				Send(new GetRoomTypeDiscountsQuery(roomTypeID));

			return result.Match(resp =>
			 Ok(resp), Problem);
		}
		[HttpGet("discounts/{discountID:guid}")]
		public async Task<IActionResult> GetDiscountById(Guid discountID)
		{
			var result = await sender.Send(new GetDiscountByIdQuery(discountID));

			return result.Match(resp =>
			 Ok(resp), Problem);
		}
		[HttpPost("discounts")]
		public async Task<IActionResult> CreateDiscount([FromBody]CreateDiscountCommand command)
		{
			var result = await sender.Send(command);

			return result.Match(resp =>
			 Ok(resp), Problem);
		}
		[HttpDelete("discounts/{discountID:guid}")]
		public async Task<IActionResult> RemoveDiscount(Guid discountID)
		{
			var result = await sender.Send(new DeleteDiscountCommand(discountID));

			return result.Match(resp =>
			 NoContent(), Problem);
		}
	}
}
