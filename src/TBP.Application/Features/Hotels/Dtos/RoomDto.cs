using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Features.Hotels.Dtos
{
	public sealed record RoomDto(
		Guid Id,
		Guid RoomTypeId,
		int AdultsCapacity,
			int ChildernCapacity,
			string View,
			decimal Rating
		);
}
