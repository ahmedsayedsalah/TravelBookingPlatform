using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Features.Bookings.Dtos;
using TBP.Application.Features.Cities.Dtos;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.City;

namespace TBP.Application.Features.Bookings.Profiles
{
	public class BookingProfile: Profile
	{
		public BookingProfile()
		{
			CreateMap<Booking, BookingDto>();
		}
	}
}
