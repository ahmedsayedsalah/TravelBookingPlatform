using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Entities.Discounts;

namespace TBP.Application.Features.Hotels.Dtos
{
	public record HotelDto
	(
	Guid Id,
	Guid CityId,
	Guid OwnerId,
	string Name,
	double Rating,
	string StreetAddress,
	string Description,
	string PhoneNumber,
	int FloorsNumber
		);
}
