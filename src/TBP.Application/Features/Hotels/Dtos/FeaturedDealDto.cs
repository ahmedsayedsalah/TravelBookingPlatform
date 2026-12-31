using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Features.Hotels.Dtos
{
	public sealed record FeaturedDealDto(
		string CityName,
		Guid HotelId,
		string HotelName,
		double HotelRating,
		Guid RoomClassId,
		decimal BaseRoomPrice,
		decimal Discount,
		decimal FinalRoomPrice
		);
}
