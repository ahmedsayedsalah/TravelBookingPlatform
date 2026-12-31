using MediatR;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Hotels.Commands.Create
{
	public sealed record CreateHotelCommand(
	Guid CityId,
	Guid OwnerId,
	string Name,
	double Rating,
	string StreetAddress,
	string Description,
	string PhoneNumber,
	int FloorsNumber
		) : IRequest<Result<HotelDto>>;
}
