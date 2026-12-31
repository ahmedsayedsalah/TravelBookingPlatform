using MediatR;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Cities.Commands.Update
{
	public sealed record UpdateCityCommand(
		 Guid Id,
		 string Name,
		 string CountryName,
		 string CountryCode,
		 string PostCode
		 ) : IRequest<Result<Updated>>;
}
