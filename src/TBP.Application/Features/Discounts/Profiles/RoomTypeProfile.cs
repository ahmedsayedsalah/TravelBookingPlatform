using AutoMapper;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Entities.Discounts;

namespace TBP.Application.Features.Discounts.Profiles
{
	public class RoomTypeProfile : Profile
	{
		public RoomTypeProfile()
		{
			CreateMap<RoomType, RoomTypeDto>();
			CreateMap<Discount, DiscountDto>();
		}
	}
}
