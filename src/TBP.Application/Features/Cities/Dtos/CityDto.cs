using TBP.Application.Features.Hotels.Dtos;

namespace TBP.Application.Features.Cities.Dtos
{
	public sealed record CityDto(
	Guid Id,
	string Name,
	string CountryName,
	string CountryCode,
	string PostCode,
	List<HotelDto>? Hotels
	);
}
