using AutoMapper;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.Hotel;

namespace TBP.Application.Features.Hotels.Profiles
{
	public class HotelProfile : Profile
	{
		public HotelProfile()
		{
			CreateMap<Hotel, HotelDto>();
			CreateMap<Room, RoomDto>();
		}
	}
}
