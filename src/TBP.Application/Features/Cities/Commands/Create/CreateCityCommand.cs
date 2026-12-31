using MediatR;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Cities.Commands.Create
{
	public sealed record CreateCityCommand(
		 string Name,
		 string CountryName,
		 string CountryCode,
		 string PostCode
		 ) : IRequest<Result<CityDto>>;
}
