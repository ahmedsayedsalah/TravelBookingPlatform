using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Entities.Discounts.Enums;

namespace TBP.Application.Features.Discounts.Dtos
{
	public record RoomTypeDto
	(
		Guid Id,
	 Guid HotelId ,
	 RoomCategory Category ,
	 decimal PricePerNight
		);
}
