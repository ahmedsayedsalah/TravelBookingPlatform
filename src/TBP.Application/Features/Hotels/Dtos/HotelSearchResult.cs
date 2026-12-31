using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Features.Hotels.Dtos
{
	public sealed record HotelSearchResult
	(
	 Guid CityId ,
	 string CityName ,
	 Guid HotelId ,
	 string HotelName,
	 double Rating ,
	 Guid RoomId ,
	 string RoomType ,
	 decimal RoomPricePerNight , 
	 decimal Discount 
		);
}
