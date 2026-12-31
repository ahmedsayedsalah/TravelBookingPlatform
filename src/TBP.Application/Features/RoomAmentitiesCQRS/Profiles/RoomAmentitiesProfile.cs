using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Entities.Discounts;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Profiles
{
	public class RoomAmentitiesProfile : Profile
	{
		public RoomAmentitiesProfile()
		{
			CreateMap<RoomAmentities, RoomAmentitiesDto>();
		}
	}
}
