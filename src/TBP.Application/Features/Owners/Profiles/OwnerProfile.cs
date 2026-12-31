using AutoMapper;
using TBP.Application.Features.Owners.Dtos;
using TBP.Domain.Entities.Owner;

namespace TBP.Application.Features.Owners.Profiles
{
	public class OwnerProfile : Profile
	{
		public OwnerProfile()
		{
			CreateMap<Owner, OwnerDto>();
		}
	}
}
