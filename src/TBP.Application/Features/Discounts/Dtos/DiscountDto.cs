using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Features.Discounts.Dtos
{
	public record DiscountDto(
		Guid Id,
	Guid RoomTypeId,
	decimal DiscountPercentage,
	DateTimeOffset FromDate ,
	DateTimeOffset EndDate 
		);
}
