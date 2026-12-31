using MediatR;
using Microsoft.AspNetCore.Mvc;
using TBP.Application.Features.Cities.Queries.GetTrending;
using TBP.Application.Features.Hotels.Queries.FeaturedDeals;
using TBP.Application.Features.Hotels.Queries.Search;

namespace TBP.API.Controllers
{
	[Route("/api/home")]
	public class HomeControllers(ISender sender) : ApiController
	{
		private readonly ISender sender = sender;

		[HttpGet("destinations/trending")]
		public async Task<IActionResult> GetTrendingCities()
		{
			var query = new GetTrendingCitiesQuery();
			var result= await sender.Send(query);

			return result.Match(resp=>
			Ok(resp),Problem);
		}
		[HttpGet("search")]
		public async Task<IActionResult> Search([FromQuery] HotelSearchQuery queryParameters)
		{
			var result = await sender.Send(queryParameters);

			return result.Match(resp =>
			Ok(resp), Problem);
		}
		
		[HttpGet("featured-deals")]
		public async Task<IActionResult> GetFeaturedDeals()
		{
			var result = await sender.Send(new GetFeaturedDealsQuery());

			return result.Match(resp =>
			Ok(resp), Problem);
		}
	}
}
