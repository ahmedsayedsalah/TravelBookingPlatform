using MediatR;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Commands.Update
{
	public sealed record UpdateHotelCommand(
	Guid Id,
	Guid CityId,
	Guid OwnerId,
	string Name,
	double Rating,
	string StreetAddress,
	string Description,
	string PhoneNumber,
	int FloorsNumber
	) : IRequest<Result<Updated>>;
}
