using MediatR;
using Microsoft.AspNetCore.Mvc;
using TBP.Application.Features.Cities.Commands.Create;
using TBP.Application.Features.Cities.Commands.Update;
using TBP.Application.Features.Cities.Queries.GetAll;
using TBP.Application.Features.Cities.Queries.GetById;

namespace TBP.API.Controllers
{
	[Route("/api/cities")]
	public class CitiesController(ISender sender) : ApiController
	{
		private readonly ISender sender = sender;

		[HttpGet]
		public async Task<IActionResult> GetCities([FromQuery]GetCitiesQuery query, CancellationToken ct)
		{
			var result = await sender.Send(query, ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetCityById(Guid id, CancellationToken ct)
		{
			var result = await sender.Send(new GetCityByIdQuery(id,true), ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}
		[HttpPost]
		public async Task<IActionResult> CreateCity(CreateCityCommand command, CancellationToken ct)
		{
			var result = await sender.Send(command, ct);

			return result.Match(
			   resp => Ok(resp), Problem);
		}

		[HttpPut]
		public async Task<IActionResult> UpdateCity(UpdateCityCommand command, CancellationToken ct)
		{
			var result = await sender.Send(command, ct);

			return result.Match(
			   resp => NoContent(), Problem);
		}
		// delete is not found, as business rules
	}
}
