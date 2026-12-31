using AutoMapper;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Entities.City;

namespace TBP.Application.Features.Cities.Profiles
{
	public class CityProfile : Profile
	{
		public CityProfile()
		{
			CreateMap<City, CityDto>();
		}
	}
}
